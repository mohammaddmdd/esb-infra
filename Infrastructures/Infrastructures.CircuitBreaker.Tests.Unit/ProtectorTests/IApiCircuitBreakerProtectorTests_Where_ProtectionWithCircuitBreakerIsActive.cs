using FakeItEasy;
using FluentAssertions;
using Infrastructures.CircuitBreaker.Tests.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers.States;

namespace Infrastructures.CircuitBreaker.Tests.Unit.ProtectorTests
{
    public class IApiCircuitBreakerProtectorTests_Where_ProtectionWithCircuitBreakerIsActive
    {
        #region properties & constructors
        private string id = "BillCharge/BillPaymentWithAccount";
        private CircuitBreakerConfigurations _config;
        private CircuiteCacheTemplateBuilder _CircuiteCacheTemplateBuilder;

        public IApiCircuitBreakerProtectorTests_Where_ProtectionWithCircuitBreakerIsActive()
        {
            _config = new CircuitBreakerConfigurations { Active = true , FailureHttpStatusCodesStr = "503,505"};
            _CircuiteCacheTemplateBuilder = new CircuiteCacheTemplateBuilder().WithId(id);
        }
        #endregion

        #region when ModuleApi's circuitbreaker is active

        #region when circuite is already available in cache
        [Fact]
        public async Task Given_There_is_Circuit_With_HalfOpenState_available_in_cache_when_for_that_api_Protect_isCalled_then_it_should_let_request_continue_and_set_moduleApi_CircuitBreaker()
        {
            _config.Active = true;
            var cacheTemplate = _CircuiteCacheTemplateBuilder.BuildInHalfOpenState();
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                    .WithId(id)
                                    .WithConfig(_config)
                                    .WithCacheTemplate(cacheTemplate)
                                    .BuildICircuitBreakerProtector();

            await sut.Protect(module);

            module.RequestModuleApi.CircuitBreaker.Should().NotBeNull();
        }

        [Fact]
        public async Task Given_There_is_Circuit_With_ClosedState_available_in_cache_when_for_that_api_Protect_isCalled_then_it_should_let_request_continue_and_set_moduleApi_CircuitBreaker()
        {
            _config.Active = true;
            var cacheTemplate = _CircuiteCacheTemplateBuilder.BuildInClosedState();
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                    .WithId(id)
                                    .WithConfig(_config)
                                    .WithCacheTemplate(cacheTemplate)
                                    .BuildICircuitBreakerProtector();

            await sut.Protect(module);

            module.RequestModuleApi.CircuitBreaker.Should().NotBeNull();
        }

        [Fact]
        public async Task Given_There_is_Circuit_With_OpenState_available_in_cache_when_for_that_api_Protect_isCalled_then_it_should_let_request_continue_and_set_moduleApi_CircuitBreaker()
        {
            _config.Active = true;
            var cacheTemplate = _CircuiteCacheTemplateBuilder.BuildInOpenState();
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                    .WithId(id)
                                    .WithConfig(_config)
                                    .WithCacheTemplate(cacheTemplate)
                                    .BuildICircuitBreakerProtector();

            Func<Task> act = () => sut.Protect(module);

            await act.Should().ThrowAsync<ServiceBusServerException>().Where(exception => exception.Message.Contains(id));
        }

        #endregion

        #region when circuite is not available in cache
        [Fact]
        public async Task Given_There_is_Not_Circuit_available_in_cache_when_Protect_isCalled_then_it_should_Create_A_circuit_in_ClosedState_And_let_request_continue_and_set_moduleApi_CircuitBreaker()
        {
            _config.Active = true;
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                 .WithId(id)
                                 .WithConfig(_config)
                                 .BuildICircuitBreakerProtector();

            await sut.Protect(module);

            module.RequestModuleApi.CircuitBreaker.Should().NotBeNull();
            module.RequestModuleApi.CircuitBreaker.CircuitState.Should().BeOfType<ClosedCircuitState>();
        }

        #endregion

        #endregion

        #region when ModuleApi's circuitbreaker is deactive
        [Fact]
        public async Task Given_ModuleApi_CircuitBreakerProtection_is_Deactive_And_There_is_Circuit_available_in_cache_when_for_that_api_Protect_isCalled_then_it_should_NOT_Use_circuitBreakerProtection_and_should_NOT_set_moduleApi_CircuitBreaker()
        {
            _config.Active = true;
            _config.FailureHttpStatusCodesStr = "503,505";
            var cacheTemplate = _CircuiteCacheTemplateBuilder.Build();
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                    .WithId(id)
                                    .WithConfig(_config)
                                    .WithCacheTemplate(cacheTemplate)
                                    .BuildICircuitBreakerProtector();

            module.RequestModuleApi.IsCircuitBreakerActive = false;

            await sut.Protect(module);

            module.RequestModuleApi.CircuitBreaker.Should().BeNull();
        }

        #endregion

        #region when ModuleApi's module type is Not rest or saop
        [Fact]
        public async Task Given_ModuleApi_ModuletType_is_NOT_rest_or_soap_when_Protect_isCalled_then_it_should_NOT_Use_circuitBreakerProtection_and_should_NOT_set_moduleApi_CircuitBreaker()
        {
            _config.Active = true;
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
    }
}
