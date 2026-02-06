using FakeItEasy;
using Infrastructures.CircuitBreaker.CacheProvider;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using System;

namespace Infrastructures.CircuitBreaker.Tests.Helpers
{
    public class CircuitBreakerContainerWrapper : CircuitBreakerContainer
    {
        public CircuitBreakerContainerWrapper(ICircuitBreakerFactory circuitBreakerFactory, IEventListener listener, 
            ICircuitBreakerCacheProvider cacheProvider, ICircuitBreakerRepository circuitBreakerRepository) 
            : base(circuitBreakerFactory, listener, cacheProvider, circuitBreakerRepository,
                  A.Fake<ILogger<CircuitBreakerContainer>>(), A.Fake<ICircuitBreakerConfigableLoggerFactory>()) { }

        protected override void RunNewTask(Action action)
        {
            action.Invoke();
        }

        protected override int GetHistoryNumber()
        {
            return 2;
        }

        protected override void StartTimer()
        {
           
        }

        public int GetAccumulatedHistories()
        {
            return histories.Count;
        }
    }
}
