using Mediator.In.ModernBanking.GetCardDepositBookRecords.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;
using System.Net;
using System.Collections.Generic;
using Mediator.In.ModernBanking.GetCardDepositBookRecords.Helpers;

namespace Mediator.In.ModernBanking.GetCardDepositBookRecords
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                Validator.ValidateToken(dispatcherMessage);
                dispatcherMessage.EndPointModel.QueryStrings = OutputRequest.GenerateQueryStringRequest(requestModel,dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Get;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("InFlowException");
                throw new MediatorException("InFlowException", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<List<Response>>();
                    if (responseModel== null || responseModel.Count == 0)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1122);
                        dispatcherMessage.EndPointResponse = Result.Create(message);
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = Result.Create(message, responseModel);
                    }
                }

                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1650);
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }

                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1865);
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                }

                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    if (responseModel.Code.ToUpper() != "INTERNAL_SERVER_ERROR")
                    {
                        message.FaMessage = responseModel.Message;
                    }
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }

                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(0);
                    dispatcherMessage.EndPointResponse = Result.Create(message);
                    dispatcherMessage.StatusCode = HttpStatusCode.OK;
                }
            }
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }

            dispatcherMessage.ContentType = "application/json";
        }

    }
}