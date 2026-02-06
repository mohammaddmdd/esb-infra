using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection;
using Infrastructures.CircuitBreaker.Infra.Configs;
using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;

namespace ServiceBus.ApiGateway.Business.MessageQueue
{
    public class NullObjectCircuitBreakerProtectionSteratey : ICircuitBreakerProtectionSteratey, IApiCircuitBreakerProtector
    {
        private ICircuitBreakerConfigableLogger _configableLogger;

        public NullObjectCircuitBreakerProtectionSteratey(ICircuitBreakerConfigableLogger configableLogger)
        {
            _configableLogger = configableLogger;
        }

        public void CheckResult(SummaryResponseMessageForCB responseMessage, string brokenMediator = null)
        {
            _configableLogger.LogTrace($"checkResult with brokenMediator :{brokenMediator} is called");
            return;
        }

        public Task Protect(ModuleModel module, Dictionary<string, DateTime> intervalLastUpdateTime = null, Semaphore runningSemaphore = null)
        {
            module.RequestModuleApi.CircuitBreakerProtectionSteratey = this;
            _configableLogger.LogTrace($"Protect called with moduuleApi Id :{module.RequestModuleApi.Id} is called");
            return Task.CompletedTask;
        }
    }
}

