using ServiceBus.ApiGateway.Infra.CircuitBreakers.Circuits;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public interface ICircuitBreakerRepository
    {
        Task AddHistory(List<ApiCircuitBreaker> circuitBreaker);
        Task AddState(ApiCircuitBreaker circuitBreaker);
        Task<bool> RemoveState(ApiCircuitBreaker circuitBreaker);
        Task<bool> RemoveState(string circuitId, bool useConnectionPool);
    }
}

