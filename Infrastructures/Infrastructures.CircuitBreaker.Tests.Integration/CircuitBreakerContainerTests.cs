//using FluentAssertions;
//using Infrastructures.CircuitBreaker.Circuits;
//using Infrastructures.CircuitBreaker.States;
//using Infrastructures.CircuitBreaker.Tests.Helpers;
//using Infrastructures.EventDispatcher;
//using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Fresh;
//using System;
//using System.Threading.Tasks;
//using Xunit;

//namespace Infrastructures.CircuitBreaker.Tests.Integration
//{
//    public class CircuitBreakerContainerTests
//    {
//        #region properties & constructors
//        private readonly EventListener _listener;
//        private readonly EventPublisher _publisher;
//        private string _id = "BillCharge/BillPay";
//        private string availableIdInCache = "1";
//        private string notAvailableEndpointId = "2";
//        private CircuitBreakerBuilder _circuitBreakerBuilder;
//        public CircuitBreakerContainerTests()
//        {
//            var eventAggregator = new EventAggregator();
//            _publisher = new EventPublisher(eventAggregator);
//            _listener = new EventListener(eventAggregator);
//            _circuitBreakerBuilder = new CircuitBreakerBuilder();
//        }
//        #endregion

//        #region No Circuit Available In Cache
//        [Fact]
//        public async Task Given_an_endPoint_has_not_savedState_in_cache_yet_and_by_calling_Get_Method_a_new_closedState_circuitBreaker_returned_when_Circuit_Succeed_Called_then_circuit_should_NOT_add_to_container()
//        {
//            var circuitBreakerContainer = new CircuitBreakerContainerBuilder().WithId(availableIdInCache).Build();
//            var circuitBreaker = await circuitBreakerContainer.Get(notAvailableEndpointId);
//            circuitBreaker.Succed();

//            (await circuitBreakerContainer.IsCircuiteBreakerAvailableInCache(notAvailableEndpointId)).Should().BeFalse();
//        }

//        [Fact]
//        public async Task Given_an_endPoint_has_not_savedState_in_cache_yet_and_by_calling_Get_Method_a_new_closedState_circuitBreaker_returned_when_Circuit_Trip_Called_then_circuit_should_be_add_to_container()
//        {
//            var circuitBreakerContainer = new CircuitBreakerContainerBuilder()
//                                            .WithListener(_listener)
//                                            .WithPublisher(_publisher)
//                                            .WithId(availableIdInCache)
//                                            .Build();

//            var circuitBreaker = await circuitBreakerContainer.Get(notAvailableEndpointId);
//            circuitBreaker.Trip();

//            (await circuitBreakerContainer.IsCircuiteBreakerAvailableInCache(notAvailableEndpointId)).Should().BeTrue();
//        }
//        #endregion

//        #region closed state circuites

//        [Fact]
//        public async Task Given_an_endPoint_has_closedState_in_cache_when_Circuit_Succeed_Called_then_circuit_should_rmoved_from_container()
//        {
//            var circuitBreakerContainer = new CircuitBreakerContainerBuilder()
//                                            .WithListener(_listener)
//                                            .WithPublisher(_publisher)
//                                            .WithId(availableIdInCache)
//                                            .Build();

//            var circuitBreaker = await circuitBreakerContainer.Get(availableIdInCache);
//            circuitBreaker.Succed();

//            (await circuitBreakerContainer.IsCircuiteBreakerAvailableInCache(availableIdInCache)).Should().BeFalse();
//        }

//        [Fact]
//        public async Task Given_an_endPoint_has_closedState_in_cache_and_its_failureCount_almost_reached_to_treshhold_when_Circuit_Trip_Called_then_circuit_with_open_state_should_updated_in_cache()
//        {
//            var clock = new FakekClock(DateTime.Now.AddDays(-1));
//            var circuit = _circuitBreakerBuilder.WithFailureTreshhold(1).WithId(_id).WithClock(clock).Build();
//            var circuitBreakerContainer = new CircuitBreakerContainerBuilder()
//                                            .WithListener(_listener)
//                                            .WithPublisher(_publisher)
//                                            .WithCircuit(circuit)
//                                            .WithClock(clock)
//                                            .Build();

//            //var circuitBreaker = await circuitBreakerContainer.Get(availableIdInCache);
//            circuit.Trip();

//            (await circuitBreakerContainer.GetCircuiteBreakerFromCache(_id)).Should().NotBeNull()
//                .And.Subject.As<ICircuitBreaker>().CircuitState.Should().BeOfType<OpenCircuitState>();
//        }

//        #endregion

//        #region half open state circuites
//        [Fact]
//        public async Task Given_an_endPoint_has_halfOpenState_in_cache_when_Circuit_Succeed_Called_then_state_should_changed_as_closed_in_container()
//        {
//            var circuit = _circuitBreakerBuilder.WithId(_id).CreateInHalfOpenState();
//            var circuitBreakerContainer = new CircuitBreakerContainerBuilder()
//                                            .WithListener(_listener)
//                                            .WithPublisher(_publisher)
//                                            .WithCircuit(circuit)
//                                            .Build();

//            circuit.Succed();

//            (await circuitBreakerContainer.GetCircuiteBreakerFromCache(_id)).Should().NotBeNull()
//                .And.Subject.As<ApiCircuitBreaker>().CircuitState.Should().BeOfType<ClosedCircuitState>();
//        }

//        [Fact]
//        public async Task Given_an_endPoint_has_halfOpenState_in_cache_when_Circuit_Trip_Called_then_state_should_changed_as_Open_in_container()
//        {
//            var clock = new FakekClock(DateTime.Now.AddDays(-1));
//            var circuit = _circuitBreakerBuilder.WithId(_id).WithClock(clock).CreateInHalfOpenState();
//            var circuitBreakerContainer = new CircuitBreakerContainerBuilder()
//                                            .WithListener(_listener)
//                                            .WithPublisher(_publisher)
//                                            .WithCircuit(circuit)
//                                            .WithClock(clock)
//                                            .Build();

//            //var circuitBreaker = await circuitBreakerContainer.Get(availableIdInCache);
//            circuit.Trip();

//            (await circuitBreakerContainer.GetCircuiteBreakerFromCache(_id)).Should().NotBeNull()
//                .And.Subject.As<ApiCircuitBreaker>().CircuitState.Should().BeOfType<OpenCircuitState>();
//        }
//        #endregion

//        #region open state circuites
//        [Fact]
//        public async Task Given_an_endPoint_has_OpenState_in_cache_and_its_intervallTime_passed_when_Circuit_GaurdMethod_Called_then_state_should_changed_as_halfOpen_in_container()
//        {
//            var clock = new FakekClock(DateTime.Now.AddDays(-1));
//            var circuit = _circuitBreakerBuilder.WithId(_id).WithTimeToWait(0).WithClock(clock).CreateInOpenState();
//            var circuitBreakerContainer = new CircuitBreakerContainerBuilder()
//                                            .WithListener(_listener)
//                                            .WithPublisher(_publisher)
//                                            .WithCircuit(circuit)
//                                            .WithClock(clock)
//                                            .Build();

//            //var circuitBreaker = await circuitBreakerContainer.Get(availableIdInCache);
//            circuit.Gaurd();

//            (await circuitBreakerContainer.GetCircuiteBreakerFromCache(_id)).Should().NotBeNull()
//                .And.Subject.As<ApiCircuitBreaker>().CircuitState.Should().BeOfType<HalfOpenCircuitState>();
//        }

       
//        #endregion
//    }
//}
