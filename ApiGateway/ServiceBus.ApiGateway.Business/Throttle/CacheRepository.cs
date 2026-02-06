using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Throttle;

namespace ServiceBus.ApiGateway.Business.Throttle
{
    public class CacheRepository : IThrottleRepository
    {
        private readonly IBackendCacheService cacheService;

        public CacheRepository(IBackendCacheService cacheService)
        {
            this.cacheService = cacheService;
        }

        public Task<string> FirstOrDefaultAsync(string key)
        {
            return cacheService.GetThrottleCounterAsync(key);
        }

        public Task SaveAsync(string key, string value)
        {
            return cacheService.AddOrUpdateThrottleCounterAsync(key, value);
        }

        public Task IncrementAsync(string key)
        {
            return cacheService.IncrementThrottleAsync(key);
        }

        public Task RemoveAsync(string key)
        {
            return cacheService.RemoveThrottleCounterAsync(key);
        }

        public Task<List<string>> GetKeysAsync(string match)
        {
            return cacheService.ThrottleExecuteAsync(match);
        }
    }
}