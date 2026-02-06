namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public interface ICircuitBreakerProtectionSterateyFactory
    {
        ICircuitBreakerProtectionSteratey CreateCircuitBreakerProtectionSteratey();
    }
}

