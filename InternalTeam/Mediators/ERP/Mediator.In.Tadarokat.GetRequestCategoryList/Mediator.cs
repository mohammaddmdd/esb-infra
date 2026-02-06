using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.In.Tadarokat.GetRequestCategoryList.Helpers;
using Mediator.In.Tadarokat.GetRequestCategoryList.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Net;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.In.Tadarokat.GetRequestCategoryList
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var token = dispatcherMessage.GetExtraValue<string>("ErpToken");
                if (string.IsNullOrEmpty(token))
                {
                    Validator.MoveToPrevMediatorToGetValidToken(dispatcherMessage);
                    return;
                }
                else
                    Validator.AddTokenToHeader(dispatcherMessage, token);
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
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, response);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1015);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var responseModelFailed = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModelFailed>();
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    if (!string.IsNullOrEmpty(responseModelFailed?.Message))
                        message.FaMessage = responseModelFailed?.Message;
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                {
                    var message = await requestManager.GetResultMessageByRsCode(804);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    Validator.MoveToPrevMediatorToGetValidToken(dispatcherMessage);
                    return;
                }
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
