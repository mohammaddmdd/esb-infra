using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.Core.Business;
using ServiceBus.ApiGateway.Core.Infra.MessageQueue;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Abstraction;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Concrete;
using ServiceBus.ApiGateway.Core.Infra.RequestProcess.Implementation;
using ServiceBus.ApiGateway.Infra.Interfaces;
using ServiceBus.ApiGateway.Infra.Log;
using ServiceBus.ApiGateway.NewWebApi.Middleware;
using SharedLibrary_Temp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.NewWebApi.Handler.EventBus
{
    public class EventProcessor : IEventProcessor
    {
        private readonly ILogger<EventProcessor> _logger;
        private readonly IServiceProvider _serviceProvider;
        private readonly IMemoryCache _memoryCache;
        private EsbRequestDelegate _requestDelegate;
        private IAppBuilder _appBuilder;

        public EventProcessor(ILogger<EventProcessor> logger, IServiceProvider serviceProvider, IMemoryCache memoryCache)
        {
            _logger = logger;
            _serviceProvider = serviceProvider;
            _memoryCache = memoryCache;
        }

        public void Init()
        {
            _appBuilder = new AppBuilder(_serviceProvider);
            _appBuilder.UseDiagnostic();
            _appBuilder.UseRequestResponseIntercept();
            _appBuilder.UseException();
            _appBuilder.UseMessageEnricher();
            _appBuilder.UseEventMediator();
            _appBuilder.UseRequestPattern();
            _appBuilder.UseRuleEngineMiddleware();
            _appBuilder.UseRedirectMiddleware();

            _requestDelegate = _appBuilder.Build();
        }

        public async Task ProccessMessage(KafkaMessageModel kafkaMessage, string mediatorName)
        {
            var requestContext = RequestContextFactory.CreateRequestContextFormKafka(kafkaMessage, _serviceProvider);
            CalculateRequestId(requestContext);
            using (LogContext.PushProperty(Constants.RequestId, requestContext.Request.Headers["RequestGUID"].ToSafeString()))
            {

                requestContext.Items.Add("MediatorName", mediatorName);
                requestContext.Items.Add("EventMessage", kafkaMessage);
                await _requestDelegate.Invoke(requestContext);
            }
        }
        private void CalculateRequestId(RequestContext context)
        {
            if (!context.Request.Headers.Any(e => e.Key.ToLowerInvariant() == "requestguid"))
                context.Request.Headers.Add(RequestIdentifier.HeaderKey, new[] { Guid.NewGuid().ToString("N") });
        }

    }
}
