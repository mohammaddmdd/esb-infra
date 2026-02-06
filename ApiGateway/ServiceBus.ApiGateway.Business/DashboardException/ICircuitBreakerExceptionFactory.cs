using ServiceBus.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Business.DashboardException
{
    public interface ICircuitBreakerExceptionFactory
    {
        EntityException CircuitbreakeStateChangeHistoryFailed(Exception ex);
        EntityException CurrentCircuitBreakerStateFailed(Exception ex);
        EntityException CloseCircuitManuallyFailed(string circuitId, Exception ex);
    }
}
