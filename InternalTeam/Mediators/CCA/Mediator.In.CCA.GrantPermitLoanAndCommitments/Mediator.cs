using Mediator.In.CCA.GrantPermitLoanAndCommitments.Helpers;
using Mediator.In.CCA.GrantPermitLoanAndCommitments.Models;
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
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Mediator.In.CCA.GrantPermitLoanAndCommitments
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {

            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                CommonHelper.ValidateToken(dispatcherMessage);
                CommonHelper.ValidateCustomerNumbers(dispatcherMessage, inputRequestModel.CustomerNumbers);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequestModel);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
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
                ResponseModel responseModel = null;
                if (!string.IsNullOrEmpty(dispatcherMessage.EndPointResponse))
                {
                    responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                }
                else
                {
                    logger.LogWarning("Endpoint response is null or empty.");
                }
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1);
                                    
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.BadRequest)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1038);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.NoContent)
                {
                    var message = await requestManager.GetResultMessageByRsCode(1122);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.PreconditionFailed)
                {
                    var message = await requestManager.GetResultMessageByRsCode(5166);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                }

                else if (dispatcherMessage.StatusCode == HttpStatusCode.InternalServerError)
                {
                    var message = await requestManager.GetResultMessageByRsCode(2949);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                }
                else
                {
                    var message = await requestManager.GetResultMessageByRsCode(3209);
                    dispatcherMessage.EndPointResponse = ResultModel.Create(message,responseModel);
                }
                dispatcherMessage.StatusCode = HttpStatusCode.OK;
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

