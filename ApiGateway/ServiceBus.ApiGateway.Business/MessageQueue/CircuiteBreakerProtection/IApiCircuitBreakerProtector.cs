using ServiceBus.ApiGateway.Core.Business.Models;
using System.Threading.Tasks;
using System.Collections.Generic;
using System;
using System.Threading;

namespace ServiceBus.ApiGateway.Business.MessageQueue.CircuiteBreakerProtection
{
    public interface IApiCircuitBreakerProtector
    {
        Task Protect(ModuleModel module, Dictionary<string, DateTime> intervalLastUpdateTime = null, Semaphore semaphor = null);
    }
}

