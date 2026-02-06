using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Infra.Log;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Infra.MediatorWatcher;
using ServiceBus.ApiGateway.NewWebApi.Helper;
using ServiceBus.ApiGateway.Core.Infra.Log;

namespace ServiceBus.ApiGateway.NewWebApi.Middleware.EventBus
{
    public class EventMediatorMiddleware
    {
        private readonly EsbRequestDelegate _next;
        private readonly ILogger<EventMediatorMiddleware> _logger;

        public EventMediatorMiddleware(
            EsbRequestDelegate next,
            ILogger<EventMediatorMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(RequestContext context, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var requestResponse = context.GetRequestResponse();
                context.Items.TryGetValue("MediatorName", out var getMediator);
                string mediatorName = getMediator.ToSafeString();

                context.Items.TryGetValue("EventMessage", out var getEventMessage);
                KafkaMessageModel kafkaMessage = (KafkaMessageModel)getEventMessage;

                if (!string.IsNullOrEmpty(mediatorName))
                {
                    var mediator = await GetMediator(mediatorName.ToUpper(), requestResponse?.Module?.RequestModuleApi?.LogState);

                    var singleflowMediator = mediator as IEventWrapperSingleFlowMediator;

                    _logger.LogInformation("StartProceessOfEvent");
                    await singleflowMediator.MediateInflow(kafkaMessage, requestResponse, requestManager, _logger, cacheService);
                    await _next(context);

                    switch (mediator)
                    {
                        case IEventWrapperMediator fullMediator:

                            kafkaMessage.Response = context.GetRequestResponse().OutComingHttpResponseBody;
                            await fullMediator.MediateOutflow(kafkaMessage, requestResponse, requestManager, _logger, cacheService);
                            break;
                        default:
                            _logger.LogInformation("MediatorIsSingleFlow");
                            break;
                    }
                }
                else
                {
                    await _next(context);
                }
            }
            catch (Exception ex)
            {

                _logger.LogWarning(ex, "ExcInEventStarterMiddleware");
            }
        }

        private async Task<IBaseMediator> GetMediator(string mediatorName, LogState? logState)
        {
            var mediator = await MediatorManagerService.GetMediator<IBaseMediator>(mediatorName, logState: logState);//@ashkan todo ask what is this?

            if (mediator != null)
            {
                return mediator;
            }

            _logger.LogError($"WrapperMediatorNotFoundFor: {mediatorName}");
            throw new MediatorException($"Wrapper Mediator: {mediatorName} Not Found", 800);
        }
    }
}
