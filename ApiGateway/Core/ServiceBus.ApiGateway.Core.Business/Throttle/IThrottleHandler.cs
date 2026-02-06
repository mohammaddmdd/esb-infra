using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Throttle
{
    public interface IThrottleHandler
    {
        Task InsertAsync(int id, RulePeriodType rulePeriodType, string date);
        Task<string> GetAsync(int id, RulePeriodType rulePeriodType, string date);
        Task IncrementAsync(int id, RulePeriodType rulePeriodType, string date);
        Task RemoveAsync(int id, RulePeriodType rulePeriodType, string date);
    }
}