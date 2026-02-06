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

namespace Mediator.Hamyari.GetOpenedDeposits
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<RequestModel>();

                dispatcherMessage.EndPointModel.EndPointUri = string.Format(dispatcherMessage.EndPointModel.EndPointUri, requestModel.CustomerNumber);

                if (!dispatcherMessage.RequestHeaders.ContainsKey("ClientIP"))
                    dispatcherMessage.RequestHeaders.Add("ClientIP", new string[] { dispatcherMessage.ClientIp });
                else
                    dispatcherMessage.RequestHeaders["ClientIP"] = new[] { dispatcherMessage.ClientIp };

                if (!dispatcherMessage.RequestHeaders.ContainsKey("CustomerNumber"))
                    dispatcherMessage.RequestHeaders.Add("CustomerNumber", new string[] { requestModel.CustomerNumber });
                else
                    dispatcherMessage.RequestHeaders["CustomerNumber"] = new[] { requestModel.CustomerNumber };

                if (!dispatcherMessage.RequestHeaders.ContainsKey("PanelType"))
                    dispatcherMessage.RequestHeaders.Add("PanelType", new string[] { requestModel.PanelType });
                else
                    dispatcherMessage.RequestHeaders["PanelType"] = new[] { requestModel.PanelType };


                dispatcherMessage.ContentType = "application/json-patch+json";
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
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
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<List<ResponseModel>>();

                    var message = await requestManager.GetResultMessageByRsCode(1);
                    dispatcherMessage.EndPointResponse = SetSuccessResult(message, responseModel);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(815);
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
        private string SetSuccessResult(Message message, List<ResponseModel> response)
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
