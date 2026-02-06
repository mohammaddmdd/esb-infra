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
using ServiceBus.ApiGateway.Core.Business.Options;
using System.Linq;
using Mediator.Ex.Edgham.KosarBilan.Interface;
using ServiceBus.ApiGateway.Core.Business.Enums;
using Mediator.Ex.Edgham.KosarBilan.Models;
using ServiceBus.ApiGateway.Core.Business.Models;
using HeaderHelper = Mediator.Ex.Edgham.KosarBilan.Helper.HeaderHelper;

namespace Mediator.Ex.Edgham.KosarBilan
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
                    inputRequest = dispatcherMessage.GetExtraValue<string>("Request-Kosar")?.JsonDeserialize<InternalRequest>();
                    if (inputRequest == null)
                    {
                        dispatcherMessage.IsPreMediationStep = true;
                        return;
                    }
                }
                else
                    inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                inputRequest.Validate();

                var uid = dispatcherMessage.GetExtraValue<string>("UID");
                if (string.IsNullOrEmpty(uid))
                {
                    uid = await requestManager.GenerateNewTid(dispatcherMessage.Client);
                    dispatcherMessage.SetExtraValue("UID", uid);
                }

                var outputRequest = OutputRequest.Set(inputRequest, dispatcherMessage.ApiOptions["EdghamBilanUserName"], dispatcherMessage.ApiOptions["KosarBilanEod"], uid);

                var auth = $"{dispatcherMessage.ApiOptions["EdghamBilanUserName"]}:{dispatcherMessage.ApiOptions["EdghamBilanPassword"]}";
                HeaderHelper.AddAuthHeader(dispatcherMessage, auth);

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

            var uid = dispatcherMessage.GetExtraValue<string>("UID");

            try
            {
                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();

                    resultModel = responseModel.OperationStatusCode == 0
                        ? ResultModel.SetSuccess(await requestManager.GetResultMessageByRsCode(1), responseModel, mappings["Kosar"])
                        : ResultModel.SetFailed(await requestManager.GetResultMessageByRsCode(0), uid, mappings["Kosar"]);
                }
                else
                    resultModel = ResultModel.SetFailed(await CalculateMessageFailedCall(dispatcherMessage, requestManager), uid, mappings["Kosar"]);
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);

                if (dispatcherMessage.GetExtraValue<bool>("IsStep"))
                    resultModel = ResultModel.SetFailed(await requestManager.GetResultMessageByRsCode(0), uid, mappings["Kosar"]);
                else
                    throw new MediatorException(ex.Message, 0);
            }

            dispatcherMessage.SetExtraValue("Response-Kosar", resultModel.ToSafeJson());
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

        #endregion
    }
}
