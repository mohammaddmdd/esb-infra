using Mediator.In.ModernBanking.CreateAttorneyDepositCustomer.Models;
using Mediator.In.ModernBanking.CreateAttorneyDepositCustomer.Helper;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Collections.Generic;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.ModernBanking.CreateAttorneyDepositCustomer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.ValidateToken(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(requestModel);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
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
                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.Conflict:
                    case HttpStatusCode.BadRequest:
                        {
                            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                            var message = await requestManager.GetResultMessageByRsCode(1038);
                            if (response.Errors == null)
                            {
                                dispatcherMessage.EndPointResponse = ResultModel.Create(message, null, response);
                            }
                            else
                            {
                                dispatcherMessage.EndPointResponse = ResultModelFailed.Create(message, null, response);
                            }
                            dispatcherMessage.StatusCode = HttpStatusCode.OK;

                            break;
                        }
                    case HttpStatusCode.Unauthorized:
                        {
                            var message = await requestManager.GetResultMessageByRsCode(1865);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                            dispatcherMessage.StatusCode = HttpStatusCode.OK;
                            break;
                        }
                    case HttpStatusCode.OK:
                        {
                            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                            var message = await requestManager.GetResultMessageByRsCode(1);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, response);
                            break;
                        }
                    default:
                        {
                            var message = await requestManager.GetResultMessageByRsCode(0);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                            dispatcherMessage.StatusCode = HttpStatusCode.OK;
                            break;

                        }
                }
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("OutflowUnhandledExc", ex);
                throw new MediatorException("OutflowUnhandledExc", 0);
            }
        }
    }
}