using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Throttle;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Business.Throttle
{
    public class ThrottleHandler : IThrottleHandler
    {
        private readonly IThrottleRepository throttleRepository;
        public ThrottleHandler(IThrottleRepository throttleRepository)
        {
            this.throttleRepository = throttleRepository;
        }

        public Task RemoveAsync(int id, RulePeriodType rulePeriodType, string date)
        {
            return throttleRepository.RemoveAsync(CacheKeys.Throttle(id, rulePeriodType, date));
        }

        public Task InsertAsync(int id, RulePeriodType rulePeriodType, string date)
        {
            return throttleRepository.SaveAsync(CacheKeys.Throttle(id, rulePeriodType, date), "1");
        }

        public Task<string> GetAsync(int id, RulePeriodType rulePeriodType, string date)
        {
            var key = CacheKeys.Throttle(id, rulePeriodType, date);

            return throttleRepository.FirstOrDefaultAsync(key);
        }

        public async Task IncrementAsync(int id, RulePeriodType rulePeriodType, string date)
        {
            string key = CacheKeys.Throttle(id, rulePeriodType, date);
            await throttleRepository.IncrementAsync(key);
        }
    }
}