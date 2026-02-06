using Mediator.In.ModernBanking.CreateUser.Models;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json.Linq;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System.Net;

namespace Mediator.In.ModernBanking.CreateUser
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                var modernBankingToken = dispatcherMessage.GetExtraValue<string>("ModernBankingToken");

                if (string.IsNullOrEmpty(modernBankingToken))
                {
                    dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.ModernBanking.GetToken");
                    dispatcherMessage.IsPreMediationStep = true;
                }
                else
                {
                    dispatcherMessage.RequestHeaders["Authorization"] = new[] { modernBankingToken };
                    dispatcherMessage.SecondaryBodyBytes = OutputRequestModel.Create(requestModel);
                    dispatcherMessage.HttpMethod = HttpMethodType.Post;
                    dispatcherMessage.ContentType = "application/json";
                }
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
                    case HttpStatusCode.Conflict:
                        {
                            var errorResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponseModel>();
                            var message = await requestManager.GetResultMessageByRsCode(1650);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, null, errorResponseModel);
                            break;
                        }
                    case HttpStatusCode.Unauthorized:
                        {
                            if (dispatcherMessage.RequestHeaders.ContainsKey("AccessToken"))
                            {
                                var message = await requestManager.GetResultMessageByRsCode(1865);
                                dispatcherMessage.EndPointResponse = ResultModel.Create(message);
                                break;
                            }
                            else
                            {
                                dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.ModernBanking.GetToken");
                                dispatcherMessage.IsPreMediationStep = true;
                                break;
                            }
                        }
                    case HttpStatusCode.OK:
                        {
                            var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                            var message = await requestManager.GetResultMessageByRsCode(1);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, responseModel);
                            break;
                        }
                    default:
                        {
                            var errorResponseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<UnsuccessResponseModel>();
                            var message = await requestManager.GetResultMessageByRsCode(0);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message, null, errorResponseModel);
                            break;

                        }
                }
                dispatcherMessage.StatusCode = HttpStatusCode.OK;

                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.SetExtraValue($"RESPONSE-{dispatcherMessage.GetMediatorName()}".ToUpper(), dispatcherMessage.EndPointResponse);

            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch("OutflowUnhandledExc", ex);
                throw new MediatorException("OutflowUnhandledExc", 0);
            }
        }
    }
}
