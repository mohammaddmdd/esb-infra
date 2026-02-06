using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;
using Mediator.Ex.Edgham.SepahBilan.Interface;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Edgham.SepahBilan.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using HeaderHelper = Mediator.Ex.Edgham.SepahBilan.Helper.HeaderHelper;

namespace Mediator.Ex.Edgham.SepahBilan
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                IRequest inputRequest;
                if (dispatcherMessage.GetExtraValue<bool>("IsStep"))
                {
                    inputRequest = dispatcherMessage.GetExtraValue<string>("Request-Sepah")?.JsonDeserialize<InternalRequest>();
                    if (inputRequest == null)
                    {
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                }
                else
                    inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                inputRequest.Validate();

                var outputRequest = OutputRequest.Set(inputRequest);

                CalculteOuyputHeaderRequest(dispatcherMessage);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            ResultModel resultModel;
            var mappings = dispatcherMessage.ApiOptions["IntegrationBanksCode"].SplitString(";")
                .Select(map => map.SplitString(":")).ToDictionary(d => d[0], d => d[1].ToSafeInt());

            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

                    resultModel = responseModel.OprDesc == @"عملیات با موافقت انجام پذیرفت"
                        ? ResultModel.SetSuccess(await requestManager.GetResultMessageByRsCode(1), responseModel, mappings["Sepah"])
                        : ResultModel.SetFailed(await requestManager.GetResultMessageByRsCode(0), mappings["Sepah"]);
                }
                else
                    resultModel = ResultModel.SetFailed(await CalculateMessageFailedCall(dispatcherMessage, requestManager), mappings["Sepah"]);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);

                if (dispatcherMessage.GetExtraValue<bool>("IsStep"))
                    resultModel = ResultModel.SetFailed(await requestManager.GetResultMessageByRsCode(0), mappings["Sepah"]);
                else
                    throw new MediatorException(ex.Message, 0);
            }

            dispatcherMessage.SetExtraValue("Response-Sepah", resultModel.ToSafeJson());
            dispatcherMessage.EndPointResponse = resultModel.ToJson();
            dispatcherMessage.ContentType = "application/json";
        }

        #region PrivateMethods

        private async Task<Message> CalculateMessageFailedCall(DispatcherMessage dispatcherMessage, IRequestManager requestManager)
        {
            switch (dispatcherMessage.StatusCode)
            {
                case System.Net.HttpStatusCode.RequestTimeout:
                    return await requestManager.GetResultMessageByRsCode(804);
                case System.Net.HttpStatusCode.ServiceUnavailable:
                    return await requestManager.GetResultMessageByRsCode(805);
                default:
                    return await requestManager.GetResultMessageByRsCode(0);
            }
        }

        private void CalculteOuyputHeaderRequest(DispatcherMessage dispatcherMessage)
        {
            HeaderHelper.RemoveRequestHeaderByKey(dispatcherMessage, new List<string> { "Authorization" });
            HeaderHelper.AddOutputRequestHeader(dispatcherMessage, "APIKEY", dispatcherMessage.ApiOptions["SepahBilanHeaderApiKey"]);
        }

        #endregion
    }
}
