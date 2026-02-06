using System;
using System.Collections.Generic;
using System.Threading;

namespace ServiceBus.ApiGateway.Core.Infra.CircuitBreakers
{
    public interface ICircuitState
    {
        ICircuitState Gaurd(Dictionary<string, DateTime> intervalLastUpdateTime = null, Semaphore semaphore = null);
        ICircuitState Succed();
        ICircuitState Trip();
        string GetSummaryForHistory();
        string GetSummaryForCache();
        void SetCircuit(ICircuitBreaker circuit);
    }
}
