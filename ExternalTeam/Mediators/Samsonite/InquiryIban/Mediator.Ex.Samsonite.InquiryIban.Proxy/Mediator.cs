using Mediator.Ex.Samsonite.InquiryIban.Proxy.Helpers;
using Mediator.Ex.Samsonite.InquiryIban.Proxy.Shares;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

namespace Mediator.Ex.Samsonite.InquiryIban.Proxy
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            var routToSamsonite = false;
            try
            {
                routToSamsonite = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, MediatorConst.Route).ToSafeBool();
                logger.MediatorInFlowData($"RouteToSamsonite:{routToSamsonite}");
                if (routToSamsonite)
                {
                    var endpointUrl = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, MediatorConst.SamsoniteEndpointUrl);
                    logger.MediatorInFlowData($"Endpoint:{endpointUrl}");
                    if (string.IsNullOrWhiteSpace(endpointUrl))
                    {
                        logger.MediatorInFlowCatch($"endpoint is null");
                        throw new MediatorException(MediatorConst.ErrorMessage, 0);
                    }
                    else
                        dispatcherMessage.SetEndPoint(uri: endpointUrl, true);
                }
                else
                {
                    var endpointUrl = CommonHelper.GetStaticValueOrApiOption(dispatcherMessage, MediatorConst.EndpointUrl,MediatorConst.IbanRequestDefValue);
                    logger.LogInformation($"proxy uri: {endpointUrl}");
                    dispatcherMessage.SetEndPoint(uri: endpointUrl, true);
                }
            }
            catch (MediatorException ex)
            {
                logger.LogWarning(ex, ex.Message);
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }
    }
}