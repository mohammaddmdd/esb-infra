namespace ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection.Sterategies
{
    public interface IApiCircuitBreakerProtectorFactory
    {
        IApiCircuitBreakerProtector CreateApiCircuitBreakerProtector();
    }
}

