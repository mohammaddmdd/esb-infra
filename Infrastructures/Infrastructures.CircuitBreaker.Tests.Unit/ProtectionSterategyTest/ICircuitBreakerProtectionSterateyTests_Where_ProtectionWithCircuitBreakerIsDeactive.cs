using FluentAssertions;
using Infrastructures.CircuitBreaker.Tests.Helpers;
using System.Threading.Tasks;
using Xunit;
using ServiceBus.ApiGateway.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;

namespace Infrastructures.CircuitBreaker.Tests.Unit.ProtectionSterategyTest
{
    public class ICircuitBreakerProtectionSterateyTests_Where_ProtectionWithCircuitBreakerIsDeactive
    {
        #region properties & constructors
        private string id = "BillCharge/BillPaymentWithAccount";
        private CircuitBreakerConfigurations _config;
        private CircuiteCacheTemplateBuilder _CircuiteCacheTemplateBuilder;

        public ICircuitBreakerProtectionSterateyTests_Where_ProtectionWithCircuitBreakerIsDeactive()
        {
            _config = new CircuitBreakerConfigurations { Active = false };
            _CircuiteCacheTemplateBuilder = new CircuiteCacheTemplateBuilder().WithId(id);
        }
        #endregion

        [Fact]
        public void Given_There_is_Circuit_in_cache_but_protection_by_circuit_is_deactive_when_for_that_api_CheckResult_isCalled_then_it_should_NOT_Protect_Via_Circuit_and_Should_NOT_set_moduleApi_CircuitBreaker()
        {
            _config.Active = false;
            _config.FailureHttpStatusCodesStr = "503,505";
            var cacheTemplate = _CircuiteCacheTemplateBuilder.Build();
            (var sut, _) =  new CircuitBreakerProtectorSterategyBuilder()
                                .WithId(id)
                                .WithConfig(_config)
                                .WithCacheTemplate(cacheTemplate)
                                .BuildICircuitBreakerProtector();

            sut.Should().BeOfType<NullObjectCircuitBreakerProtectionSteratey>();

        }

    }
}
