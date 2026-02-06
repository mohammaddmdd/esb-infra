using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Throttle
{
    public interface ISubscriptionThrottleService
    {
        Task<bool> CheckLimitationsAsync(SubscriptionApiModel entity);
        Task IncrementAsync(SubscriptionApiModel entity);
    }
}