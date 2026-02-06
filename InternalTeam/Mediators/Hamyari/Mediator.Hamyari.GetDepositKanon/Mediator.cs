using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using System.Net;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Hamyari.GetDepositKanon
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var request = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                await ValidateRequest(request);

                dispatcherMessage.EndPointModel.EndPointUri = string.Format(dispatcherMessage.EndPointModel.EndPointUri, request.DepositNumber);

                if (!string.IsNullOrEmpty(request.CustomerNumber))
                {
                    if (!dispatcherMessage.RequestHeaders.ContainsKey("CustomerNumber"))
                        dispatcherMessage.RequestHeaders.Add("CustomerNumber", new[] { request.CustomerNumber });
                    else
                        dispatcherMessage.RequestHeaders["CustomerNumber"] = new[] { request.CustomerNumber };
                }

                if (!string.IsNullOrEmpty(request.BankerCode))
                {
                    if (!dispatcherMessage.RequestHeaders.ContainsKey("BankerCode"))
                        dispatcherMessage.RequestHeaders.Add("BankerCode", new[] { request.BankerCode });
                    else
                        dispatcherMessage.RequestHeaders["BankerCode"] = new[] { request.BankerCode };
                }

                if (!dispatcherMessage.RequestHeaders.ContainsKey("PanelType"))
                    dispatcherMessage.RequestHeaders.Add("PanelType", new[] { request.PanelType });
                else
                    dispatcherMessage.RequestHeaders["PanelType"] = new[] { request.PanelType };

                if (!dispatcherMessage.RequestHeaders.ContainsKey("ClientIP"))
                    dispatcherMessage.RequestHeaders.Add("ClientIP", new[] { dispatcherMessage.ClientIp });
                else
                    dispatcherMessage.RequestHeaders["ClientIP"] = new[] { dispatcherMessage.ClientIp };

                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "application/json-patch+json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message);
                throw new MediatorException(exception.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = SetSuccessResult(message, responseModel);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(2939);
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, message.FaMessage);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.NotFound)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1122);
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, message.FaMessage);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.NoContent)
                {
                    var message = await requestManager.GetResultMessageByRsCode(2940);
                    dispatcherMessage.EndPointResponse = SetUnsuccessResponse(message.RsCode, message.FaMessage);
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch(exception.Message, exception);
                throw new MediatorException(exception.Message, 0);
            }
            dispatcherMessage.StatusCode = HttpStatusCode.OK;
            dispatcherMessage.ContentType = "application/json";
        }

        private async Task ValidateRequest(RequestModel request)
        {
            if (string.IsNullOrEmpty(request.CustomerNumber) && string.IsNullOrEmpty(request.BankerCode))
                throw new MediatorException("", 1038, new List<ErrorItem>
                {
                    new ErrorItem {Code = 2941, ParamName = "CustomerNumber"},
                    new ErrorItem {Code = 2941, ParamName = "BankerCode"}
                });

            if (!string.IsNullOrEmpty(request.CustomerNumber) && !string.IsNullOrEmpty(request.BankerCode))
                throw new MediatorException("", 1038, new List<ErrorItem>
                {
                    new ErrorItem {Code = 1038, ParamName = "CustomerNumber"},
                    new ErrorItem {Code = 1038, ParamName = "BankerCode"}
                });
        }

        private string SetSuccessResult(Message message, ResponseModel response)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                ResultData = response
            }.ToJson();
        }

        private string SetUnsuccessResponse(int rsCode, string responseMessage)
        {
            return new
            {
                IsSuccess = false,
                RsCode = rsCode,
                Message = responseMessage
            }.ToJson();
        }
    }
}
