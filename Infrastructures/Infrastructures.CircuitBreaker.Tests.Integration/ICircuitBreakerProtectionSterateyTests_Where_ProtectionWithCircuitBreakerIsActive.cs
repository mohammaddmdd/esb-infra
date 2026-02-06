using Infrastructures.CircuitBreaker.Tests.Helpers;
using Xunit;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Cache;
using FakeItEasy;
using System;
using ServiceBus.ApiGateway.NewWebApi.Tests.Infrastructure.Fixtures.Fresh;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using FluentAssertions;

namespace Infrastructures.CircuitBreaker.Tests.Unit.ProtectionSterategyTest
{
    public class ICircuitBreakerProtectionSteratey_IntegrateWith_EventListenerAndEventPublisher_Tests_Where_ProtectionWithCircuitBreakerIsActive
    {
        #region properties & constructors
        private string id = "BillCharge/BillPaymentWithAccount";
        private CircuitBreakerConfigurations _config;
        private IEventListener _listener;
        private IEventPublisher _publisher;
        private IBackendCacheService _backendCacheService;
        private ICircuitBreakerRepository _repository;
        private CircuitBreakerProtectorSterategyBuilder _protectionSterategyBuilder = new CircuitBreakerProtectorSterategyBuilder();

        public ICircuitBreakerProtectionSteratey_IntegrateWith_EventListenerAndEventPublisher_Tests_Where_ProtectionWithCircuitBreakerIsActive()
        {
            _config = new CircuitBreakerConfigurations { Active = true, FailureHttpStatusCodesStr = "503,505"};

            _backendCacheService = A.Fake<IBackendCacheService>();
            _repository = A.Fake<ICircuitBreakerRepository>();
            var eventAggregator = new EventAggregator();
            _listener = new EventListener(eventAggregator);
            _publisher = new EventPublisher(eventAggregator);
            _protectionSterategyBuilder
                .WithId(id)
                .WithEventListener(_listener)
                .WithEventPublisher(_publisher);
        }
        #endregion
        
        #region Closed State

        #region Success ResponseMessage
        
        [Fact]
        public void Given_Circuit_is_in_ClosedState_with_UnstableCondition_when_responseMessage_Is_Success_and_CheckResult_isCalled_then_it_should_Remove_Circuit_From_Cache()
        {
            
            (var sut, var module) = _protectionSterategyBuilder
                                        .WithConfig(_config)
                                        .WithIBackendCacheService(_backendCacheService)
                                        .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .BuildInClosedStateWithFailure();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = true });


            A.CallTo(()=> _backendCacheService.RemoveCircuitBreaker(A<string>.That.Contains(id)))
                    .MustHaveHappened(1, Times.Exactly);
        }

        

        #endregion

        #region unsuccess Response - Not Reached To treshhold
        [Fact]
        public void Given_circuite_is_in_Closed_State_and_responseMessage_Is_NOT_Success_And_ResponseMessage_HttpStatusCode_Is_In_CircuitBreaker_Range_when_CheckResult_isCalled_then_AddOrUpdate_Circuit_In_Cache()
        {
            var now = DateTime.Now;
            var clock = new FakekClock(now);

            _config.FailureHttpStatusCodesStr = "408";

            (var sut, var module) = _protectionSterategyBuilder
                                        .WithConfig(_config)
                                        .WithIBackendCacheService(_backendCacheService)
                                        .WithClock(clock)
                                        .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .WithClock(clock)
                                                        .WithFailureTreshhold(5)
                                                        .BuildInClosedStateWithFailure();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 408 });

            A.CallTo(() => _backendCacheService
                            .AddOrUpdateCircuitBreaker(A<string>.That.Contains(id), A<CircuiteCacheTemplate>.Ignored))
                            .MustHaveHappened(1, Times.Exactly);
        }

        [Fact]
        public void Given_circuite_is_in_Closed_State_and_responseMessage_Is_NOT_Success_And_ResponseMessage_HttpStatusCode_Is_In_CircuitBreaker_Range_when_CheckResult_isCalled_then_then_it_should_Add_logHistory_In_memory()
        {
            var now = DateTime.Now;
            var clock = new FakekClock(now);

            _config.FailureHttpStatusCodes = new List<int> { 408 };

            (var sut, var module) = _protectionSterategyBuilder
                                        .WithConfig(_config)
                                        .WithCircuitBreakerRepository(_repository)
                                        .WithClock(clock)
                                        .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .WithClock(clock)
                                                        .BuildInClosedStateWithFailure();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 408 });

            _protectionSterategyBuilder.GetAccumulatedHistoriesInMwemoryInMemory().Should().Be(1);
        }

        #endregion

        #region unsuccess Response - Reached To treshhold
        [Fact]
        public void Given_circuite_is_in_Closed_State_and_reach_to_treshhold_and_responseMessage_Is_NOT_Success_And_ResponseMessage_HttpStatusCode_Is_In_CircuitBreaker_Range_when_CheckResult_isCalled_then_AddOrUpdate_Circuit_In_Cache()
        {
            var now = DateTime.Now;
            var clock = new FakekClock(now);

            _config.FailureHttpStatusCodesStr = "408";

            (var sut, var module) = _protectionSterategyBuilder
                                        .WithConfig(_config)
                                        .WithIBackendCacheService(_backendCacheService)
                                        .WithClock(clock)
                                        .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .WithClock(clock)
                                                        .WithFailureTreshhold(1)
                                                        .BuildInClosedStateWithFailure();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 408 });

            A.CallTo(() => _backendCacheService
                            .AddOrUpdateCircuitBreaker(A<string>.That.Contains(id), A<CircuiteCacheTemplate>.Ignored))
                            .MustHaveHappened(1, Times.Exactly);
        }

        [Fact]
        public void Given_circuite_is_in_Closed_State_and_reach_to_treshhold_and_responseMessage_Is_NOT_Success_And_ResponseMessage_HttpStatusCode_Is_In_CircuitBreaker_Range_when_CheckResult_isCalled_then_then_it_should_add_logHistory_to_memory()
        {
            var now = DateTime.Now;
            var clock = new FakekClock(now);

            _config.FailureHttpStatusCodes = new List<int> { 408 };

            (var sut, var module) = _protectionSterategyBuilder
                                        .WithConfig(_config)
                                        .WithCircuitBreakerRepository(_repository)
                                        .WithClock(clock)
                                        .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .WithClock(clock)
                                                        .WithFailureTreshhold(1)
                                                        .BuildInClosedStateWithFailure();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 408 });

            _protectionSterategyBuilder.GetAccumulatedHistoriesInMwemoryInMemory().Should().Be(1);
        }

        #endregion

        #endregion

        #region halfOpen State
        #region Success ResponseMessage

        [Fact]
        public void Given_Circuit_is_in_HalfOpenState_when_responseMessage_Is_Success_and_CheckResult_isCalled_then_it_should_Remove_Circuit_From_Cache()
        {

            (var sut, var module) = _protectionSterategyBuilder
                                        .WithConfig(_config)
                                        .WithIBackendCacheService(_backendCacheService)
                                        .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .BuildInHalfOpenState();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = true });


            A.CallTo(() => _backendCacheService.RemoveCircuitBreaker(A<string>.That.Contains(id)))
                    .MustHaveHappened(1, Times.Exactly);
        }

        [Fact]
        public void Given_Circuit_is_in_HalfOpenState_when_responseMessage_Is_Success_and_CheckResult_isCalled_then_it_should_Add_logHistory_in_memory()
        {
            (var sut, var module) = _protectionSterategyBuilder
                                        .WithConfig(_config)
                                        .WithCircuitBreakerRepository(_repository)
                                        .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .BuildInHalfOpenState();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = true });


            _protectionSterategyBuilder.GetAccumulatedHistoriesInMwemoryInMemory().Should().Be(1);
        }

        #endregion

        #region Success ResponseMessage

        [Fact]
        public void Given_Circuit_is_in_HalfOpenState_when_responseMessage_Is_NOT_Success_and_CheckResult_isCalled_then_it_should_AdOrUpdate_Circuit_in_Cache()
        {
            _config.FailureHttpStatusCodesStr = "408";

            (var sut, var module) = _protectionSterategyBuilder
                                        .WithConfig(_config)
                                        .WithIBackendCacheService(_backendCacheService)
                                        .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .BuildInHalfOpenState();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode= 408 });


            A.CallTo(() => _backendCacheService
                             .AddOrUpdateCircuitBreaker(A<string>.That.Contains(id), A<CircuiteCacheTemplate>.Ignored))
                             .MustHaveHappened(1, Times.Exactly);
        }

        [Fact]
        public void Given_Circuit_is_in_HalfOpenState_when_responseMessage_Is_NOT_Success_and_CheckResult_isCalled_then_it_should_Add_logHistory_In_memory()
        {
            _config.FailureHttpStatusCodes = new List<int> { 408 };

            (var sut, var module) = _protectionSterategyBuilder
                                        .WithConfig(_config)
                                        .WithCircuitBreakerRepository(_repository)
                                        .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .BuildInHalfOpenState();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 408 });

            _protectionSterategyBuilder.GetAccumulatedHistoriesInMwemoryInMemory().Should().Be(1);
        }

        #endregion
        #endregion

    }
}
