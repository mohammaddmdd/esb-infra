using Mediator.In.ModernBanking.InquiryAttorneryDeposit.Helpers;
using Mediator.In.ModernBanking.InquiryAttorneryDeposit.Models;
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

namespace Mediator.In.ModernBanking.InquiryAttorneryDeposit
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                ValidationHelper.ValidateMandatoryInput(inputRequest);
                //ValidationHelper.ValidateToken(dispatcherMessage);
                dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(inputRequest);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = "application/json";
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("InflowUnhandledExc", ex);
                throw new MediatorException("InflowUnhandledExc", 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.InternalServerError:
                    case HttpStatusCode.BadRequest:
                        {
                            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponseModel>();
                            var message = await requestManager.GetResultMessageByRsCode(1650);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, null, response);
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
                            var response = dispatcherMessage.EndPointResponse.JsonDeserialize<SuccessResponseModel>();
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
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName().ToUpper()}", dispatcherMessage.EndPointResponse);
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("OutflowUnhandledExc", ex);
                throw new MediatorException("OutflowUnhandledExc", 0);
            }
        }
    }
}