using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Threading.Tasks;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;
using Mediator.Ex.Edgham.BilanProxy.Models;

namespace Mediator.Ex.Edgham.BilanProxy
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                var bankCodeMappings = dispatcherMessage.ApiOptions["IntegrationBanksCode"]
                              .SplitString(";")
                              .Select(map => map.SplitString(":"))
                              .ToDictionary(d => d[0], d => d[1].ToSafeInt());
                inputRequest.Validate(bankCodeMappings.Values.ToList());


                var outputRequest = ExtractBanksBilans(inputRequest, bankCodeMappings);

                foreach (var bankName in outputRequest.Keys)
                    dispatcherMessage.SetExtraValue($"Request-{bankName}", outputRequest[bankName].ToJson());

                dispatcherMessage.SetExtraValue("IsStep", true);
                dispatcherMessage.SetExtraValue("UID", await requestManager.GenerateNewTid(dispatcherMessage.Client));

                dispatcherMessage.IsPreMediationStep = true;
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

        private Dictionary<string, OutputRequestModel> ExtractBanksBilans(InputRequest inputRequest, Dictionary<string, int> bankCodeMappings)
        {
            var bankCodes = inputRequest.Bilans.Select(b => b.BankCode).Distinct().ToList();

            return bankCodes.ToDictionary(bankCode => bankCodeMappings.First(c => c.Value == bankCode).Key, bankCode => OutputRequestModel.SetByBankCode(inputRequest, bankCode));
        }

        #endregion
    }
}
