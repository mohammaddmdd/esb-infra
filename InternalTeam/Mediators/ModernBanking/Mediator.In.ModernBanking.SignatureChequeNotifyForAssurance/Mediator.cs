using Mediator.In.ModernBanking.SignatureChequeNotifyForAssurance.Helper;
using Mediator.In.ModernBanking.SignatureChequeNotifyForAssurance.Models;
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

namespace Mediator.In.ModernBanking.SignatureChequeNotifyForAssurance
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var extraValue = dispatcherMessage.GetExtraValue<string>($"REQUEST-{dispatcherMessage.GetMediatorName()}"?.ToUpper());
                var requestModel = string.IsNullOrEmpty(extraValue)
                    ? dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>()
                    : extraValue.JsonDeserialize<InputRequestModel>();
                CommonHelper.ValidateToken(dispatcherMessage);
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
                    case HttpStatusCode.BadRequest:
                        {
                            var message = await requestManager.GetResultMessageByRsCode(1038);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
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
                            var message = await requestManager.GetResultMessageByRsCode(1);
                            dispatcherMessage.EndPointResponse = ResultModel.Create(message);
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
