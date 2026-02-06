using Microsoft.Extensions.Logging;
using Serilog;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using System;
using System.Threading.Tasks;

namespace External.Test.Unit.Infrastructure
{
    public abstract class MediatorInitializer<T> where T : IBaseMediator
    {

        public T Mediator => (T)Activator.CreateInstance(typeof(T));
        public DispatcherMessage DispatcherMessage { get; set; }
        public Microsoft.Extensions.Logging.ILogger Logger { get; set; }
        public IRequestManager RequestManager { get; set; }
        public IBackendCacheService CacheService { get; set; }

        public MediatorInitializer()
        {
            var configs = new LoggerConfiguration()
               .Enrich.FromLogContext()
                .WriteTo.Console()
                    .CreateLogger();
            StaticLogger.Logger = configs;
            MockSystemSetting.InitializeSettings();

            Logger = new Moq.Mock<Microsoft.Extensions.Logging.ILogger>().Object;
            DispatcherMessage = MockDispatcherMessage.Initialize();
            RequestManager = new MockRequestManager();
            CacheService = MockBackendService.Initialize();

        }
    }

}
