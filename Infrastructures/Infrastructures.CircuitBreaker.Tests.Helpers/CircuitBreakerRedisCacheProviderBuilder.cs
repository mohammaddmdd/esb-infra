using FakeItEasy;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.ConfigProvider.DependencyInjection;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using System;
using System.Threading.Tasks;

namespace Infrastructures.CircuitBreaker.Tests.Helpers
{
    public class CircuitBreakerRedisCacheProviderBuilder
    {
        private string _id = "BillCharge/BillPaymentWithAccount";
        private ICircuitBreakerFactory _circuitBreakerFactory = A.Fake<ICircuitBreakerFactory>();
        private IScopedInstanceFactory _fakeScopedInstanceFactory = A.Fake<IScopedInstanceFactory>();
        private IBackendCacheService _backendCacheService= A.Fake<IBackendCacheService>();
        private CircuiteCacheTemplate _circuitcacheTemplate = new CircuiteCacheTemplate()
        {
            Id = "BillCharge/BillPaymentWithAccount",
            BrokenMediator = "Mediator.Erp.GetToken",
            ReporterNodeId = "SamadzadeganPc",
            circuitBreakerStateChanger = CircuitBreakerStateChanger.Automated,
            CircuitState = String.Empty,
            CreationDateTime = DateTime.Now,
            LastUpdateDateTime = DateTime.Now
        };
        
        public CircuitBreakerRedisCacheProviderBuilder WithId(string id)
        {
            _id = id;
            return this;
        }

        public CircuitBreakerRedisCacheProviderBuilder WithCircuiteCacheTemplate(CircuiteCacheTemplate circuitInCache)
        {
            _circuitcacheTemplate = circuitInCache;
            return this;
        }

        public CircuitBreakerRedisCacheProviderBuilder WithCircuitBreakerFactory(ICircuitBreakerFactory factory)
        {
            _circuitBreakerFactory = factory;
            return this;
        }

        public CircuitBreakerRedisCacheProviderBuilder WithIBackendCacheService(IBackendCacheService backendCacheService)
        {
            _backendCacheService = backendCacheService;
            return this;
        }

        public CircuitBreakerRedisCacheProviderWrapper Build()
        {
            var cacheProvider = new CircuitBreakerRedisCacheProviderWrapper(_fakeScopedInstanceFactory, _circuitBreakerFactory);
            cacheProvider.BackendCacheService = _backendCacheService;

            A.CallTo(()=> cacheProvider.BackendCacheService
                            .GetCircuitBreakerAsync(A<string>.That.Contains(_id)))
                            .Returns(Task.FromResult(_circuitcacheTemplate));
            
            return cacheProvider;

        }
    }
}
