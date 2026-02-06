using FakeItEasy;
using FluentAssertions;
using System;
using Xunit;
using Infrastructures.CircuitBreaker.Tests.Helpers;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.States;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events;

namespace Infrastructures.CircuitBreaker.Tests.Unit
{
    public class CircuitBreaker_OpenState_Tests
    {
        #region properties & constructors
        private string id = "BillCharge/BillPay";
        private CircuitBreakerBuilder _builder;

        public CircuitBreaker_OpenState_Tests()
        {
            _builder = new CircuitBreakerBuilder();
        }

        #endregion

        [Fact]
        public void Given_circuit_is_in_Open_state_and_its_intervalTime_NOT_Passed_when_its_gaurd_method_has_called_then_it_Should_prevent_request_from_continue()
        {
            var circuitBreaker = _builder.WithId(id).CreateInOpenState();

            Action act = () => circuitBreaker.Gaurd();

            act.Should().Throw<CircuitIsOpenException>();
        }

        [Fact]
        public void Given_circuit_is_in_Open_state_and_its_intervalTime_Passed_when_its_gaurd_method_has_been_called_then_circuite_state_Should_change_to_halfOpen_and_let_request_continue()
        {
            var circuitBreaker = _builder.WithTimeToWait(0).WithId(id).CreateInOpenState();

            circuitBreaker.Gaurd();

            circuitBreaker.CircuitState.Should().BeOfType<HalfOpenCircuitState>();
        }

        [Fact]
        public void Given_circuit_is_in_Open_state_Thus_its_Succeed_Method_Shuld_NOT_Be_Called_if_it_calls_Then_It_should_Throws_NotSupportedException()
        {
            var circuitBreaker = _builder.WithId(id).CreateInOpenState();

            Action act = () => circuitBreaker.Succed();

            act.Should().Throw<NotSupportedException>();
        }

        [Fact]
        public void Given_circuit_is_in_Open_state_Thus_its_Trip_Method_Shuld_NOT_Be_Called_if_it_calls_Then_It_should_Throws_NotSupportedException()
        {
            var circuitBreaker = _builder.WithId(id).CreateInOpenState();

            Action act = () => circuitBreaker.Trip();

            act.Should().Throw<NotSupportedException>();
        }

        [Fact]
        public void if_circuit_goes_to_OpenState_then_its_Should_Publish_CircuiteHalfOpened_Event()
        {
            var circuitBreaker = _builder.WithId(id).CreateInOpenState();

            A.CallTo(() => circuitBreaker.CircuitState.As<OpenCircuitState>()
                            .EventPublisher.Publish(A<CircuiteOpened>.Ignored)).MustHaveHappened(1, Times.Exactly);
        }

        //[Fact]
        //public void if_circuit_goes_to_OpenState_byMonitoring_then_its_Should_Publish_CircuiteHalfOpened_Event_with_its_Flag_Set_As_Opened_by_monitor()
        //{
        //    var circuitBreaker = _builder.WithId(id).CreateInOpeneStateByMonitr();

        //    A.CallTo(() => circuitBreaker.CircuitState.As<OpenCircuitState>()
        //                    .EventPublisher.Publish(A<CircuiteOpened>.That.Matches(@event=> @event.IsStateOpenedByCircuitMonitoring == true)))
        //                    .MustHaveHappened(1, Times.Exactly);
        //}
    }
}
