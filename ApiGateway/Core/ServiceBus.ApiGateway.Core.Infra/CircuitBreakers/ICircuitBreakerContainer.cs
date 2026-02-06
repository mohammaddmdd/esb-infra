using ServiceBus.ApiGateway.Core.Infra.CircuitBreakers;
using ServiceBus.ApiGateway.Core.Infra.Log;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits
{
    public interface ICircuitBreakerContainer
    {
        Task<ICircuitBreaker> Get(string moduleApiPath, int timeToWaitInSeconds, int treshhold, CircuitBreakerConfigurations config , LogState? logState);
        //Task<ICircuitBreaker> IsServiceAvailable(string id);
    }
}

