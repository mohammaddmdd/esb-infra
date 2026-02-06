using FakeItEasy;
using FluentAssertions;
using Infrastructures.CircuitBreaker.Tests.Helpers;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.States;
using Xunit;

namespace Infrastructures.CircuitBreaker.Tests.Unit
{
    public class CircuitBreaker_ClosedState_Tests
    {
        #region properties & constructors
        private string id = "1";
        private CircuitBreakerBuilder builder;

        public CircuitBreaker_ClosedState_Tests()
        {
            builder = new CircuitBreakerBuilder();
        }

        #endregion

        [Fact]
        public void If_circuit_is_in_closed_state_and_its_gaurd_method_has_called_then_it_Should_let_request_to_continue()
        {
            var circuitBreaker = builder.WithId(id).Build(); 

            circuitBreaker.Gaurd();

            circuitBreaker.CircuitState.Should().BeOfType<ClosedCircuitState>();
        }

        [Fact]
        public void Given_circuit_is_in_closed_state_and_its_failure_count_Not_reached_to_treshhold_when_one_more_time_it_breakes_then_its_state_should_remain_as_before()
        {
            var circuitBreaker = builder.WithId(id).Build();

            circuitBreaker.Trip();

            circuitBreaker.CircuitState.Should().BeOfType<ClosedCircuitState>();
        }

        [Fact]
        public void Given_circuit_is_in_closed_state_when_it_breakes_then_it_should_Publish_CircuiteClosedStateGoesInUnstableCondition_event()
        {
            var circuitBreaker = builder.WithId(id).Build();

            circuitBreaker.Trip();
            A.CallTo(() => circuitBreaker.CircuitState.As<ClosedCircuitState>()
                            .EventPublisher.Publish(A<CircuiteClosedStateGoesInUnstableCondition>.Ignored)).MustHaveHappened(1, Times.Exactly);
        }

        [Fact]
        public void Given_circuit_is_in_closed_state_and_its_failure_count_reached_to_treshhold_when_one_more_time_it_breakes_then_circuite_state_Should_change_to_Open_and_prevent_request_from_continue()
        {
            var circuitBreaker = builder.WithFailureTreshhold(1).WithId(id).BuildInClosedState();

            circuitBreaker.Trip();

            circuitBreaker.CircuitState.Should().BeOfType<OpenCircuitState>();
        }

        [Fact]
        public void Given_circuit_is_in_closed_state_if_Succeed_Method_Called_then_it_should_let_request_to_continue()
        {
            var circuitBreaker = builder.WithId(id).Build();

            circuitBreaker.Succed();

            circuitBreaker.CircuitState.As<ClosedCircuitState>().FailureCount.Should().Be(0);
        }

        [Fact]
        public void Given_circuit_is_in_closed_state_if_Trip_Method_Called_then_its_failureCounter_should_increase()
        {
            var circuitBreaker = builder.WithId(id).Build();
            var failureCount = circuitBreaker.CircuitState.As<ClosedCircuitState>().FailureCount;

            circuitBreaker.Trip();

            circuitBreaker.CircuitState.As<ClosedCircuitState>().FailureCount.Should().Be(failureCount + 1);
        }

        [Fact]
        public void Given_circuit_is_in_closed_state_if_it_contains_Previous_Failures_and_Succeed_Method_Called_then_its_Should_Publish_CircuiteClosedAndStabled()
        {
            var circuitBreaker = builder.WithId(id).BuildInClosedStateWithFailareCount();
            circuitBreaker.Succed();

            A.CallTo(() => circuitBreaker.CircuitState.As<ClosedCircuitState>()
                            .EventPublisher.Publish(A<CircuiteClosedAndStabled>.Ignored)).MustHaveHappened(1, Times.Exactly);
        }
    }
}
