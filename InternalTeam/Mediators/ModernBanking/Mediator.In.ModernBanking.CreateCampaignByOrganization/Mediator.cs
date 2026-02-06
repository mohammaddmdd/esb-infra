using Mediator.In.ModernBanking.CreateCampaignByOrganization.Helpers;
using Mediator.In.ModernBanking.CreateCampaignByOrganization.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net;

namespace Mediator.In.ModernBanking.CreateCampaignByOrganization
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                Validator.ValidateToken(dispatcherMessage);
                Validator.ValidateLimitation(dispatcherMessage, inputRequestModel);
                dispatcherMessage.SecondaryBodyBytes = OutputRequest.GenerateRequestBody(inputRequestModel);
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
                switch (dispatcherMessage.StatusCode)
                {
                    case HttpStatusCode.BadRequest:
                        {
                            var errorResponse = dispatcherMessage.EndPointResponse.JsonDeserialize<ErrorResponseModel>();
                            var message = await requestManager.GetResultMessageByRsCode(1038);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, null, errorResponse);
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
                            if (response != null)
                            {
                                var message = await requestManager.GetResultMessageByRsCode(1);
                                dispatcherMessage.EndPointResponse = ResultModel.Create(message, response);
                            }
                            else
                            {
                                var message = await requestManager.GetResultMessageByRsCode(1122);
                                dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                            }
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
            catch (Exception exception)
            {
                logger.MediatorOutFlowCatch("OutFlowException", exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }
    }
}
