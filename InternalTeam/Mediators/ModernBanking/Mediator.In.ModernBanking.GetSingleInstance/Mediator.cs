using Mediator.In.ModernBanking.GetSingleInstance.Helpers;
using Mediator.In.ModernBanking.GetSingleInstance.Models;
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

namespace Mediator.In.ModernBanking.GetSingleInstance
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                CommonHelper.ValidateToken(dispatcherMessage);
                OutputRequestModel.Create(inputRequest, dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InFlowException", ex);
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                Message message;
                ResponseModelFailed responseModelFailed;
                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.OK:

                        var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModelSuccess>();
                        if (response != null && response.Instance != null)
                        {
                            var transactionTypeCode = dispatcherMessage.GetExtraValue<string>("TransactionTypeCode");
                            message = await requestManager.GetResultMessageByRsCode(1);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, transactionTypeCode, response);

                        }
                        else
                        {
                            message = await requestManager.GetResultMessageByRsCode(0);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                        break;

                    case HttpStatusCode.BadRequest:
                        responseModelFailed = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModelFailed>();
                        if (!string.IsNullOrEmpty(responseModelFailed.Code) && responseModelFailed.Code.Contains("VALIDATION_ERROR"))
                        {
                            message = await requestManager.GetResultMessageByRsCode(1650);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, null, null, responseModelFailed);
                        }
                        else
                        {
                            message = await requestManager.GetResultMessageByRsCode(0);
                            if (!string.IsNullOrEmpty(responseModelFailed?.Message))
                            {
                                message.FaMessage = responseModelFailed?.Message;
                            }
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        }
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        break;

                    case HttpStatusCode.InternalServerError:
                        responseModelFailed = dispatcherMessage.EndPointResponse?.JsonDeserialize<ResponseModelFailed>();
                        message = await requestManager.GetResultMessageByRsCode(0);
                        if (!string.IsNullOrEmpty(responseModelFailed?.Message))
                            message.FaMessage = responseModelFailed?.Message;
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;
                        break;

                    case HttpStatusCode.Unauthorized:
                        message = await requestManager.GetResultMessageByRsCode(1865);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        break;

                    default:
                        message = await requestManager.GetResultMessageByRsCode(0);
                        dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                        break;
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}