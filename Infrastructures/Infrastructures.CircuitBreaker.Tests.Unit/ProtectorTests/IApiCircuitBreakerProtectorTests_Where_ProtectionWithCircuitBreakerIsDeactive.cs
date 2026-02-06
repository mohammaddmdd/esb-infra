using FluentAssertions;
using Infrastructures.CircuitBreaker.Tests.Helpers;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using System.Threading.Tasks;
using Xunit;

namespace Infrastructures.CircuitBreaker.Tests.Unit.ProtectorTests
{
    public class IApiCircuitBreakerProtectorTests_Where_ProtectionWithCircuitBreakerIsDeactive
    {
        #region properties & constructors
        private string id = "BillCharge/BillPaymentWithAccount";
        private CircuitBreakerConfigurations _config;
        private CircuiteCacheTemplateBuilder _CircuiteCacheTemplateBuilder;

        public IApiCircuitBreakerProtectorTests_Where_ProtectionWithCircuitBreakerIsDeactive()
        {
            _config = new CircuitBreakerConfigurations { Active = false };
            _CircuiteCacheTemplateBuilder = new CircuiteCacheTemplateBuilder().WithId(id);
        }
        #endregion

        [Fact]
        public async Task Given_There_is_Circuit_With_HalfOpenState_available_in_cache_when_for_that_api_Protect_isCalled_then_it_should_NOT_Protect_Via_Circuit_and_Should_NOT_set_moduleApi_CircuitBreaker()
        {
            _config.Active = false;
            var cacheTemplate = _CircuiteCacheTemplateBuilder.BuildInHalfOpenState();
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                    .WithId(id)
                                    .WithConfig(_config)
                                    .WithCacheTemplate(cacheTemplate)
                                    .BuildICircuitBreakerProtector();

            await sut.Protect(module);

            module.RequestModuleApi.CircuitBreaker.Should().BeNull();
        }

        [Fact]
        public async Task Given_There_is_Circuit_With_ClosedState_available_in_cache_when_for_that_api_Protect_isCalled_then_it_shouldNOT_Protect_Via_Circuit_and_Should_NOT_set_moduleApi_CircuitBreaker()
        {
            _config.Active = false;
            var cacheTemplate = _CircuiteCacheTemplateBuilder.BuildInClosedState();
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                     .WithId(id)
                                     .WithConfig(_config)
                                     .WithCacheTemplate(cacheTemplate)
                                     .BuildICircuitBreakerProtector();

            await sut.Protect(module);

            module.RequestModuleApi.CircuitBreaker.Should().BeNull();
        }

        [Fact]
        public async Task Given_There_is_Circuit_With_OpenState_available_in_cache_when_for_that_api_Protect_isCalled_then_it_NOT_Protect_Via_Circuit_and_Should_NOT_set_moduleApi_CircuitBreaker()
        {
            _config.Active = false;
            var cacheTemplate = _CircuiteCacheTemplateBuilder.BuildInOpenState();
            (var sut, var module) = new CircuitBreakerProtectorSterategyBuilder()
                                    .WithId(id)
                                    .WithConfig(_config)
                                    .WithCacheTemplate(cacheTemplate)
                                    .BuildICircuitBreakerProtector();

            await sut.Protect(module);

            module.RequestModuleApi.CircuitBreaker.Should().BeNull();
        }
    }
}
