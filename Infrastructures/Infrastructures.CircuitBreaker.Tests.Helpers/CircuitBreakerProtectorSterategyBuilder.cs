using FakeItEasy;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.MessageQueue;
using ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Fresh;
using System;

namespace Infrastructures.CircuitBreaker.Tests.Helpers
{

    public class CircuitBreakerProtectorSterategyBuilder
    {
        private IClock _clock = new FakekClock(DateTime.Now);
        private IEventPublisher _eventPublisher = A.Fake<IEventPublisher>();
        private IEventListener _eventListener = A.Fake<IEventListener>();
        private ICircuitBreakerRepository _reposiory = A.Fake<ICircuitBreakerRepository>();
        private CircuitBreakerConfigurations _config = new CircuitBreakerConfigurations()
        {
            Active = true,
            FailureHttpStatusCodesStr = "500:599,408",
            FailureTreshhold = 5,
            TimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds = 100000
        };
        private IBackendCacheService _backendCacheService = A.Fake<IBackendCacheService>();
        private ILogger<CircuitBreakerProtectionSterategy> _logger = A.Fake<ILogger<CircuitBreakerProtectionSterategy>>();
        private CircuiteCacheTemplate _cacheTemplate = null;
        private string _apiUri = "BillPaymentWithAccount";
        private string _moduleSection = "BillCharge";
        private string _id = "BillCharge/BillPaymentWithAccount";
        private string _failureCodes = "";
        private CircuitBreakerContainerWrapper _container;

        public CircuitBreakerProtectorSterategyBuilder WithId(string id)
        {
            _id = id;
            return this;
        }

        public CircuitBreakerProtectorSterategyBuilder WithEventListener(IEventListener eventListener)
        {
            _eventListener = eventListener;
            return this;
        }
        public CircuitBreakerProtectorSterategyBuilder WithClock(IClock clock)
        {
            _clock = clock;
            return this;
        }

        public CircuitBreakerProtectorSterategyBuilder WithCircuitBreakerRepository(ICircuitBreakerRepository repository)
        {
            _reposiory = repository;
            return this;
        }

        public CircuitBreakerProtectorSterategyBuilder WithEventPublisher(IEventPublisher eventPublisher)
        {
            _eventPublisher = eventPublisher;
            return this;
        }

        public CircuitBreakerProtectorSterategyBuilder WithConfig(CircuitBreakerConfigurations config)
        {
            _config = config;
            return this;
        }

        public CircuitBreakerProtectorSterategyBuilder WithCacheTemplate(CircuiteCacheTemplate cacheTemplate)
        {
            _cacheTemplate = cacheTemplate;
            return this;
        }

        public CircuitBreakerProtectorSterategyBuilder WithIBackendCacheService(IBackendCacheService backendCacheService)
        {
            _backendCacheService = backendCacheService;
            return this;
        }
        public CircuitBreakerProtectorSterategyBuilder WithModuleFailureCodes(string codes)
        {
            _failureCodes = codes;
            return this;
        }

        public (IApiCircuitBreakerProtector, ModuleModel module) BuildICircuitBreakerProtector()
        {
            var factory = BuildFactory();
            var module = BuildModuleModel();
            SystemSettings.RequestManagerOptions = new RequestManagerOptions()
            {
                CircuitBreakerActivation = _config.Active,
                CircuitBreakerFailureTreshhold = _config.FailureTreshhold,
                CircuitBreakerLogInfoActivation = true,
                CircuitBreakeTimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds = _config.TimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds,
                CircuitBreakeFailureHttpStatusCodes = _config.FailureHttpStatusCodesStr,

            };
            return (factory.CreateApiCircuitBreakerProtector(), module);
        }


        public (ICircuitBreakerProtectionSteratey, ModuleModel module) BuildICircuitBreakerProtectionSterategy()
        {
            var factory = BuildFactory();
            var module = BuildModuleModel();
            SystemSettings.RequestManagerOptions = new RequestManagerOptions()
            {
                CircuitBreakerActivation = _config.Active,
                CircuitBreakerFailureTreshhold = _config.FailureTreshhold,
                CircuitBreakerLogInfoActivation = true,
                CircuitBreakeTimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds = _config.TimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds,
                CircuitBreakeFailureHttpStatusCodes = _config.FailureHttpStatusCodesStr,

            };

            var sterategy = factory.CreateCircuitBreakerProtectionSteratey();
            SetModuleOnProtectr(sterategy, module);
            return (sterategy, module);
        }

        #region private methods
        private void SetModuleOnProtectr(ICircuitBreakerProtectionSteratey sterategy, ModuleModel module)
        {
            var apiCircuitBreakerActivation = module.RequestModuleApi.IsCircuitBreakerActive;
            module.RequestModuleApi.IsCircuitBreakerActive = false;
            ((IApiCircuitBreakerProtector)sterategy).Protect(module);
            module.RequestModuleApi.IsCircuitBreakerActive = apiCircuitBreakerActivation;
        }

        private CircuitBreakerProtectionFactory BuildFactory()
        {
            var circuitBreakerFactory = new CircuitBreakerFactoryWrapper(_config, _eventPublisher, _clock);

            var cacheProvider = new CircuitBreakerRedisCacheProviderBuilder()
                .WithId(_id)
                .WithCircuiteCacheTemplate(_cacheTemplate)
                .WithCircuitBreakerFactory(circuitBreakerFactory)
                .WithIBackendCacheService(_backendCacheService)
                .Build();

            _container = new CircuitBreakerContainerWrapper(
                circuitBreakerFactory,
                _eventListener,
                cacheProvider,
                _reposiory);

            var configableLoggerFactory = A.Fake<ICircuitBreakerConfigableLoggerFactory>();

            //_scopedInstanceFactory.Create<ICircuitBreakerConfigableLogger<CircuitBreakerContainer>>()
            var factory = new CircuitBreakerProtectionFactoryWrapper( _container, _logger, configableLoggerFactory, _config.FailureHttpStatusCodesStr);
            return factory;
        }

        public int GetAccumulatedHistoriesInMwemoryInMemory()
        {
            return _container.GetAccumulatedHistories();
        }

        private ModuleModel BuildModuleModel()
        {
            var moduleApi = new ModuleApiModelBuilder()
                .WithApiUrl(_apiUri)
                .WithCircuitBreakerActivation(_config.Active).
                 WithCircuitBreakerFailingHttpStatusCodes(_failureCodes)
                 .Build();

            moduleApi.IsCircuitBreakerActive = true;
            var module = new ModuleModelBuilder().WithModuleSection(_moduleSection).WithRequestModuleApi(moduleApi).Build();
            return module;
        }
        #endregion
    }

}
