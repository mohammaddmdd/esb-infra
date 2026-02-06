using FakeItEasy;
using FluentAssertions;
using Infrastructures.CircuitBreaker.Tests.Helpers;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.States;
using Xunit;

namespace Infrastructures.CircuitBreaker.Tests.Unit
{
    public class CircuitBreaker_HalfOpenState_Tests
    {
        #region properties & constructors
        private string Id = "BillCharge/BillPay";
        private CircuitBreakerBuilder _circuitBreakerBuilder;

        public CircuitBreaker_HalfOpenState_Tests()
        {
            _circuitBreakerBuilder = new CircuitBreakerBuilder();
        }

        #endregion

        [Fact]
        public void If_circuit_is_in_halfOpen_state_and_its_gaurd_method_has_called_then_it_Should_let_request_to_continue()
        {
            var circuitBreaker = _circuitBreakerBuilder.WithId(Id).CreateInHalfOpenState();

            circuitBreaker.Gaurd();

            circuitBreaker.CircuitState.Should().BeOfType<HalfOpenCircuitState>();
        }

        [Fact]
        public void If_circuit_is_in_halfOpen_state_and_its_Succeed_method_has_called_then_its_state_should_change_to_closed_state_and_let_request_to_continue()
        {
            var circuitBreaker = _circuitBreakerBuilder.WithId(Id).CreateInHalfOpenState();

            circuitBreaker.Succed();

            circuitBreaker.CircuitState.Should().BeOfType<ClosedCircuitState>();
        }

        [Fact]
        public void If_circuit_is_in_halfOpen_state_and_its_Trip_method_has_called_then_its_state_should_change_to_open_state_and_let_request_to_continue()
        {
            var circuitBreaker = _circuitBreakerBuilder.WithId(Id).CreateInHalfOpenState();

            circuitBreaker.Trip();

            circuitBreaker.CircuitState.Should().BeOfType<OpenCircuitState>();
        }

        [Fact]
        public void if_circuit_goes_to_halfOpenState_then_its_Should_Publish_CircuiteHalfOpened_Event()
        {
            var circuitBreaker = _circuitBreakerBuilder.WithId(Id).CreateInHalfOpenState();

            A.CallTo(() => circuitBreaker.CircuitState.As<HalfOpenCircuitState>()
                            .EventPublisher.Publish(A<CircuiteHalfOpened>.Ignored)).MustHaveHappened(1, Times.Exactly);
        }
    }
}
