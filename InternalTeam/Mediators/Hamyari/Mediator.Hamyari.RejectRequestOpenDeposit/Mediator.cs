using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;


namespace Mediator.Hamyari.RejectRequestOpenDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
            dispatcherMessage.HttpMethod = ServiceBus.ApiGateway.Core.Business.Enums.HttpMethodType.Put;
            dispatcherMessage.ContentType = "application/json-patch+json";

        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endpointResponse;
            try
            {
                if (dispatcherMessage.StatusCode == System.Net.HttpStatusCode.OK && string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    endpointResponse = new
                    {
                        IsSuccess = true,
                        message.RsCode,
                        Message = message.FaMessage
                    }.ToJson();
                }
                else
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("Hamyari", responseModel.ErrorCode.ToString());
                    endpointResponse = new
                    {
                        IsSuccess = false,
                        message.RsCode,
                        responseModel.Message
                    }.ToJson();
                }
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("CastingExcepion", 0);
            }

            dispatcherMessage.ContentType = "application/json";
            dispatcherMessage.StatusCode = System.Net.HttpStatusCode.OK;
            dispatcherMessage.EndPointResponse = endpointResponse;
        }
    }
}
