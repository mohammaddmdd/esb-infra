using FakeItEasy;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.DateTimeTravelProvider;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Fresh;
using System;

namespace Infrastructures.CircuitBreaker.Tests.Helpers
{
    public class CircuitBreakerBuilder
    {
        private CircuitBreakerFactoryWrapper _factory;
        private IEventPublisher _eventPublisher;
        private IClock _clock = new FakekClock(DateTime.Now);
        private int _timeToWait = 200000;
        //private long _refreshFromCache = 200000;
        private int _failureTreshhold = 3;
        private string _id = "BillCharge/BillPay";

        public CircuitBreakerBuilder()
        {
            _eventPublisher = A.Fake<IEventPublisher>();
        }
       public CircuitBreakerBuilder WithEventPublisher(IEventPublisher eventPublisher)
       {
            _eventPublisher = eventPublisher;
            return this;
       }

        public CircuitBreakerBuilder WithClock(IClock clock)
        {
            _clock = clock;
            return this;
        }
        public CircuitBreakerBuilder WithId(string id)
        {
            _id = id;
            return this;
        }
        public CircuitBreakerBuilder WithFailureTreshhold(int failureTreshhold)
        {
            _failureTreshhold = failureTreshhold;
            return this;
        }
        //public CircuitBreakerBuilder WithRefreshFromCache(long refreshFromCache)
        //{
        //    _refreshFromCache = refreshFromCache;
        //    return this;
        //}
        public CircuitBreakerBuilder WithTimeToWait(int timeToWait)
        {
            _timeToWait = timeToWait;
            return this;
        }

        public ICircuitBreaker Build()
        {
            var config = new CircuitBreakerConfigurations
            {
                //UseLocalCacheAdditionToReddis = _useLocalAndRemoteCache,
                TimeToWaitToSwitchFromOpenStateToHalfOpenInSeconds = _timeToWait,
                FailureTreshhold = _failureTreshhold,
                //RefreshFromCacheTime = _refreshFromCache
            };

            _factory = new CircuitBreakerFactoryWrapper(config, _eventPublisher, _clock);
            return _factory.Create(_id);
        }

        public ICircuitBreaker BuildInClosedState()
        {
            return (CircuitBreakerWrapper)Build();
        }
        
        public ICircuitBreaker BuildInClosedStateWithFailure()
        {
            var circuit = (CircuitBreakerWrapper)Build();
            circuit.SetStateAsClosedWithFailure();
            return circuit;
        }
        public ICircuitBreaker BuildInClosedStateWithFailareCount()
        {
            var circuit = (CircuitBreakerWrapper)Build();
            circuit.SetStateAsClosedWithFailure();
            return circuit;
        }
        public ICircuitBreaker BuildInHalfOpenState()
        {
            var circuit = (CircuitBreakerWrapper)Build();
            circuit.SetStateAsHalfOpen();
            return circuit;
        }

        //public ICircuitBreaker CreateInOpeneStateByMonitr()
        //{
        //    var circuit = (CircuitBreakerWrapper)Build();
        //    circuit.SetStateAsOpenByMonitoring();
        //    return circuit;
        //}

        public ICircuitBreaker CreateInOpenState()
        {
            var circuit = (CircuitBreakerWrapper)Build();
            circuit.SetStateAsOpen();
            return circuit;
        }

        public ICircuitBreaker CreateInHalfOpenState()
        {
            var circuit = (CircuitBreakerWrapper)Build();
            circuit.SetStateAsHalfOpen();
            return circuit;
        }
    }
}
