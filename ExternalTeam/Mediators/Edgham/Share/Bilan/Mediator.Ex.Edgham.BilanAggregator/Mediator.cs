using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;
using Mediator.Ex.Edgham.BilanAggregator.Models;

namespace Mediator.Ex.Edgham.BilanAggregator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var mappings = dispatcherMessage.ApiOptions["IntegrationBanksCode"].SplitString(";")
                               .Select(map => map.SplitString(":")).ToDictionary(d => d[0], d => d[1].ToSafeInt());

                var internalRequest = ExtractInternalRequestModels(dispatcherMessage, mappings);
                var integratedBilanResults = ExtractBilanResults(internalRequest);
                var integratedErrorOccuredBanks = ExtractErrorOccuredBankCodes(internalRequest);
                dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
                dispatcherMessage.IsSuccessStatusCode = true;
                dispatcherMessage.EndPointResponse = ResultModel.Set(await requestManager.GetResultMessageByRsCode(1), integratedBilanResults, integratedErrorOccuredBanks, dispatcherMessage.GetExtraValue<string>("UID")).ToJson();
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        #region PrivateMethods

        private static List<int> ExtractErrorOccuredBankCodes(List<InternalRequest> internalRequest)
        {
            var integratedErrorOccuredBanks = new List<int>();
            foreach (var item in internalRequest)
            {
                if (item?.ResultData?.ErrorOccurredBank != null)
                    integratedErrorOccuredBanks.Add(item.ResultData.ErrorOccurredBank.GetValueOrDefault());
            }

            return integratedErrorOccuredBanks;
        }

        private static List<Bilan> ExtractBilanResults(List<InternalRequest> internalRequests)
        {
            var integratedBilans = new List<Bilan>();

            foreach (var item in internalRequests)
            {
                if (item?.ResultData?.Bilans != null && item.ResultData.Bilans.Any())
                    integratedBilans.AddRange(item.ResultData.Bilans);
            }

            return integratedBilans;
        }

        private static List<InternalRequest> ExtractInternalRequestModels(DispatcherMessage dispatcherMessage, Dictionary<string, int> mappings)
        {
            var internalRequestModels = new List<InternalRequest>();

            foreach (var bankName in mappings.Keys)
            {
                var reqModel = dispatcherMessage.GetExtraValue<string>($"Response-{bankName}");
                if (reqModel != null)
                    internalRequestModels.Add(reqModel.JsonDeserialize<InternalRequest>());
            }

            return internalRequestModels;
        }

        #endregion
    }
}
