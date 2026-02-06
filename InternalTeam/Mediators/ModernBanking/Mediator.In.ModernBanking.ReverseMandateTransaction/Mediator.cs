using Mediator.In.ModernBanking.ReverseMandateTransaction.Helper;
using Mediator.In.ModernBanking.ReverseMandateTransaction.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.ReverseMandateTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                CommonHelper.ValidateToken(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequestModel);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;

            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException", exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message = new Message();
                dynamic serializeResult = null;
                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.OK:
                          message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        break;
                    case HttpStatusCode.Unauthorized:
                          message = await requestManager.GetResultMessageByRsCode(1711);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        break;
                    case HttpStatusCode.BadRequest:
                        message = await requestManager.GetResultMessageByRsCode(1038);
                        serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModelFailed>();
                        var errorModel = serializeResult as ResponseModelFailed;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message, errorModel);
                        break;
                    default:
                        message = await requestManager.GetResultMessageByRsCode(0);
                        serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModelFailed>();
                           errorModel = serializeResult as ResponseModelFailed;
                        if (!string.IsNullOrEmpty(errorModel.Title))
                            message.FaMessage = errorModel.Title;
                        if(dispatcherMessage.StatusCode != HttpStatusCode.TooManyRequests)
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        break;
                };

                         
                
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
