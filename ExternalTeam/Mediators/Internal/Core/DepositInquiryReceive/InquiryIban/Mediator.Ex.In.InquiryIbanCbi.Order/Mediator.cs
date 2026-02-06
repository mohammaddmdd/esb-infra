using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Threading.Tasks;


namespace Mediator.Ex.In.InquiryIbanCbi.Order
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            RequestModel requestModel = null;
            try
            {
                var requestBody = dispatcherMessage.BodyBytes.ConvertToString();
                requestModel = requestBody.JsonDeserialize<RequestModel>();
                requestModel.Validate();
                var InquiryIbanRequest = OutputRequestModel.Set(requestModel).ToJson();
                dispatcherMessage.SetExtraValue("ExtraRequestModel", ExtraRequestModel.Set(requestModel).ToJson());
                dispatcherMessage.SetExtraValue("InquiryIbanRequest", InquiryIbanRequest);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                await SetCatchBlockEndPointResponseAsync(dispatcherMessage, requestModel, requestManager, ex.Data["InvalidParam"].ToString());
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                SetCatchBlockEndPointResponse(dispatcherMessage, requestModel);
            }
        }

        private void SetCatchBlockEndPointResponse(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            dispatcherMessage.EndPointResponse = ResponseModel.Set(requestModel, "06").ToJson();
            dispatcherMessage.FlowState = false;
        }

        private async Task SetCatchBlockEndPointResponseAsync(DispatcherMessage dispatcherMessage, RequestModel requestModel, IRequestManager requestManager, string invalidParam)
        {
            var endpoint = await ResponseModel.SetAsync(requestModel, "06", requestManager, invalidParam);
            dispatcherMessage.EndPointResponse = endpoint.ToJson();
            dispatcherMessage.FlowState = false;
        }
    }
}
