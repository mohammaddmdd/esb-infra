
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System;
using System.Net;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Exceptions;

namespace Mediator.Hamyari.RejectRequestCreatRealCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();
            dispatcherMessage.RequestHeaders.Add("ClientIP", new[] { dispatcherMessage.ClientIp });

            dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
            dispatcherMessage.HttpMethod = ServiceBus.ApiGateway.Core.Business.Enums.HttpMethodType.Put;
            dispatcherMessage.ContentType = "application/json-patch+json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            string endpointResponse;
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    endpointResponse = new
                    {
                        IsSuccess = true,
                        Message = message.FaMessage,
                        message.RsCode
                    }.ToJson();

                }
                else
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var message = await requestManager.GetThirdPartyResultMessages("Hamyari", response.ErrorCode.ToString());
                    endpointResponse = new
                    {
                        IsSuccess = false,
                        response.Message,
                        message.RsCode
                    }.ToJson();
                }
            }
            catch (Exception ex)
            {
                var message = await requestManager.GetResultMessageByRsCode(0);
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(message.FaMessage, message.RsCode);
            }

            dispatcherMessage.EndPointResponse = endpointResponse;
            dispatcherMessage.StatusCode = HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";
        }
    }
}
