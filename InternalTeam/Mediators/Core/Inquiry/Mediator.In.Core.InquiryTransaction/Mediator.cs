using Mediator.In.Core.InquiryTransaction.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.In.Core.InquiryTransaction
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
              
                var serviceCallName = dispatcherMessage.GetExtraValue<string>("ServiceCallName");
                if (!string.IsNullOrEmpty(serviceCallName))
                {
                    switch (serviceCallName)
                    {
                        case "Satna":
                            dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
                            dispatcherMessage.EndPointModel.EndPointUri += "InternalServices/InquirySatna";
                            break;
                        case "Paya":
                            dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
                            dispatcherMessage.EndPointModel.EndPointUri += "InternalServices/InquiryPaya";
                            break;
                        case "IssueDocument":
                            dispatcherMessage.SecondaryBodyBytes = dispatcherMessage.BodyBytes;
                            dispatcherMessage.EndPointModel.EndPointUri += "InternalServices/InquiryIssueDocument";
                            break;
                        default:
                            break;
                    }


                }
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
                 
                var mediatorName = dispatcherMessage.GetMediatorName();
                dispatcherMessage.SetExtraValue($"RESPONSE-{mediatorName}", dispatcherMessage.EndPointResponse);
                var hasNewPayaHeader = dispatcherMessage.ResponseHeaders.TryGetValue("IsFromNewPaya", out string[] val);
                dispatcherMessage.SetExtraValue("FromNewPaya", hasNewPayaHeader && val.FirstOrDefault().ToSafeBool());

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
