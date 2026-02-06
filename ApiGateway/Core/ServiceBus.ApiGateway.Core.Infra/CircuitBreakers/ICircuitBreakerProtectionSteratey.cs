namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public interface ICircuitBreakerProtectionSteratey
    {
        void CheckResult(SummaryResponseMessageForCB responseMessage, string brokenMediator = null);

    }
}

