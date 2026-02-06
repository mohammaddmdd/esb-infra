using FluentAssertions;
using Infrastructures.CircuitBreaker.Tests.Helpers;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Enums;
using FakeItEasy;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.EventDispatcher;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.Events;

namespace Infrastructures.CircuitBreaker.Tests.Unit.ProtectionSterategyTest
{
    public class ICircuitBreakerProtectionSterateyTests_Where_ProtectionWithCircuitBreakerIsActive
    {
        #region properties & constructors
        private string id = "BillCharge/BillPaymentWithAccount";
        private CircuitBreakerConfigurations _config;
        private CircuiteCacheTemplateBuilder _CircuiteCacheTemplateBuilder;
        private IEventPublisher _publisher = A.Fake<IEventPublisher>();

        public ICircuitBreakerProtectionSterateyTests_Where_ProtectionWithCircuitBreakerIsActive()
        {
            _config = new CircuitBreakerConfigurations { Active = true };
            _CircuiteCacheTemplateBuilder = new CircuiteCacheTemplateBuilder().WithId(id);
        }
        #endregion

        #region when ModuleApi's circuitbreaker is active

        #region closed state
        
        [Fact]
        public void Given_Circuit_is_in_ClosedState_and_responseMessage_Is_NOT_Success_And_ResponseMessage_HttpStatusCode_Is_Not_In_CircuitBreaker_Global_Range_when_CheckResult_isCalled_then_it_should_continue_successfully()
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                .WithId(id)
                                .WithConfig(_config)
                                .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.IsCircuitBreakerActive = true;
            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder().Build();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 507 });
        }

        [Fact]
        public void Given_Circuit_is_in_ClosedState__responseMessage_Is_NOT_Success_And_ResponseMessage_HttpStatusCode_Is_Not_In_CircuitBreaker_api_specified_Range_when_CheckResult_isCalled_then_it_should_only_consider_api_codes_and_continue_successfully()
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                .WithId(id)
                                .WithConfig(_config)
                                .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.IsCircuitBreakerActive = true;
            module.RequestModuleApi.CircuitBreakerFailingHttpStatusCodes = "504";
            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder().Build();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 505 });
        }

        [Fact]
        public void Given_Circuit_is_in_ClosedState_with_UnstableCondition_when_responseMessage_Is_Success_and_CheckResult_isCalled_then_it_should_Raise_CircuiteClosedAndStabled_event()
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                .WithId(id)
                                .WithConfig(_config)
                                .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.IsCircuitBreakerActive = true;
            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .BuildInClosedStateWithFailure();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = true });


            A.CallTo(() => _publisher.Publish(A<CircuiteClosedAndStabled>.Ignored))
                    .MustHaveHappened(1, Times.Exactly);
        }

        [Theory]
        [InlineData("error")]
        [InlineData("")]
        public void Given_Circuit_is_in_ClosedState_and_responseMessage_Is_NOT_Success_And_ResponseMessage_HttpStatusCode_Is_In_CircuitBreaker_Global_Range_when_CheckResult_isCalled_then_It_should_Raise_CircuiteClosedStateGoesInUnstableCondition_event_and_continue_successfully(string contentError)
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                .WithId(id)
                                .WithConfig(_config)
                                .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.IsCircuitBreakerActive = true;
            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .BuildInClosedStateWithFailure();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 505, Content = contentError });
            
            A.CallTo(() => _publisher.Publish(A<CircuiteClosedStateGoesInUnstableCondition>.Ignored))
                    .MustHaveHappened(1, Times.Exactly);

        }

        [Theory]
        [InlineData("error")]
        [InlineData("")]
        public void Given_Circuit_is_in_ClosedState_responseMessage_Is_NOT_Success_And_ResponseMessage_HttpStatusCode_Is_In_CircuitBreaker_Global_Range_when_CheckResult_isCalled_then_It_should_set_Fault_in_Api_and_continue_successfully(string contentError)
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                .WithId(id)
                                .WithConfig(_config)
                                .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.IsCircuitBreakerActive = true;
            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder().Build();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 505, Content = contentError });
            module.RequestModuleApi.CircuitBreaker.FailureCode.Should().Be("505");
            module.RequestModuleApi.CircuitBreaker.FailureContent.Should().Be(contentError);
        }

        [Theory]
        [InlineData("error")]
        [InlineData("")]
        public void Given_Circuit_is_in_ClosedState_responseMessage_Is_NOT_Success_And_ResponseMessage_HttpStatusCode_Is_In_CircuitBreaker_api_specified_Range_when_CheckResult_isCalled_then_It_should_set_Fault_in_Api_and_continue_successfully(string contentError)
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                .WithId(id)
                                .WithConfig(_config)
                                .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.IsCircuitBreakerActive = true;
            module.RequestModuleApi.CircuitBreakerFailingHttpStatusCodes = "504";
            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder().Build();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 504, Content = contentError });
            module.RequestModuleApi.CircuitBreaker.FailureCode.Should().Be("504");
            module.RequestModuleApi.CircuitBreaker.FailureContent.Should().Be(contentError);
        }

        [Theory]
        [InlineData("error")]
        [InlineData("")]
        public void Given_Circuit_is_in_ClosedState__responseMessage_Is_NOT_Success_And_ResponseMessage_HttpStatusCode_Is_In_CircuitBreaker_specified_Range_when_CheckResult_isCalled_then_It_should_Raise_CircuiteClosedStateGoesInUnstableCondition_event_and_continue_successfully(string contentError)
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                .WithId(id)
                                .WithConfig(_config)
                                .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.IsCircuitBreakerActive = true;
            module.RequestModuleApi.CircuitBreakerFailingHttpStatusCodes = "504";
            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .BuildInClosedStateWithFailure();

            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 504, Content = contentError });

            A.CallTo(() => _publisher.Publish(A<CircuiteClosedStateGoesInUnstableCondition>.Ignored))
                    .MustHaveHappened(1, Times.Exactly);

        }
        #endregion

        #region HalfOpenState

        [Fact]
        public void Given_Circuit_is_in_HalfOpenState_and_ModuleApi_CircuitBreakerProtection_is_active_when_responseMessage_Is_Success_and_CheckResult_isCalled_then_it_should_raise_CircuiteClosedAndStabled_event_successfully()
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                .WithId(id)
                                .WithConfig(_config)
                                .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.IsCircuitBreakerActive = true;
            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .BuildInHalfOpenState();
            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = true});

            A.CallTo(() => _publisher.Publish(A<CircuiteClosedAndStabled>.Ignored))
                    .MustHaveHappened(1, Times.Exactly);
        }

        [Fact]
        public void Given_Circuit_is_in_HalfOpenState_and_ModuleApi_CircuitBreakerProtection_is_active_when_responseMessage_Is_Not_success_and_CheckResult_isCalled_then_it_should_change_as_open_and_it_should_raise_CircuiteOpened_event()
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                .WithId(id)
                                .WithConfig(_config)
                                .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.IsCircuitBreakerActive = true;
            module.RequestModuleApi.CircuitBreaker = new CircuitBreakerBuilder()
                                                        .WithId(id)
                                                        .WithEventPublisher(_publisher)
                                                        .BuildInHalfOpenState();
            sut.CheckResult(new SummaryResponseMessageForCB() { IsSuccessStatusCode = false, HttpStatusCode = 505});

            A.CallTo(() => _publisher.Publish(A<CircuiteOpened>.Ignored))
                    .MustHaveHappened(1, Times.Exactly);
        }

        #endregion

        #region when ModuleApi's module type is Not rest or saop
        [Fact]
        public async Task Given_ModuleApi_ModuletType_is_NOT_rest_or_soap_when_CheckResult_isCalled_then_it_should_NOT_CheckResult()
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            var cacheTemplate = _CircuiteCacheTemplateBuilder.Build();
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                    .WithId(id)
                                    .WithConfig(_config)
                                    .WithCacheTemplate(cacheTemplate)
                                    .BuildICircuitBreakerProtector();
            module.ModuleType = ModuleType.OwinQueue;

            await sut.Protect(module);

            module.RequestModuleApi.CircuitBreaker.Should().BeNull();
        }
        #endregion

        #endregion

        #region when ModuleApi's circuitbreaker is deactive
        [Fact]
        public void Given_ModuleApi_CircuitBreakerProtection_is_active_when_CheckResult_isCalled_then_it_should_NOT_CheckResult()
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                .WithId(id)
                                .WithConfig(_config)
                                .BuildICircuitBreakerProtectionSterategy();

            module.RequestModuleApi.IsCircuitBreakerActive = false;

            sut.CheckResult(new SummaryResponseMessageForCB());
        }

        #endregion

        
    }
}
