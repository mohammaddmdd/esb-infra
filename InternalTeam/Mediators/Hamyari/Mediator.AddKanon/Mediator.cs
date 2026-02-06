using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.Hamyari.AddKanon
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

            dispatcherMessage.RequestHeaders.Add("ClientIP", new[] { dispatcherMessage.ClientIp});            
            dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
            dispatcherMessage.HttpMethod = HttpMethodType.Post;
            dispatcherMessage.ContentType = "application/json-patch+json";
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                string result;
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    result = new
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
                    result = new
                    {
                        IsSuccess = false,
                        response.Message,
                        message.RsCode
                    }.ToJson();

                }
                dispatcherMessage.EndPointResponse = result;
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.StatusCode = HttpStatusCode.OK; 
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}
