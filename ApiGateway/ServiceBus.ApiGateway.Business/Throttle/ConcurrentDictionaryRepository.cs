using ServiceBus.ApiGateway.Core.Business.Throttle;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Business.Throttle
{
    public class ConcurrentDictionaryRepository : IThrottleRepository
    {
        private static ConcurrentDictionary<string, string> cache = new ConcurrentDictionary<string, string>();

        public Task<string> FirstOrDefaultAsync(string key)
        {
            return Task.FromResult<string>(null);
        }

        public Task SaveAsync(string key, string value)
        {
            return Task.FromResult(0);
        }

        public Task RemoveAsync(string key)
        {
            return Task.FromResult(0);
        }

        public Task IncrementAsync(string key)
        {
            throw new NotImplementedException();
        }

        public Task<List<string>> GetKeysAsync(string match)
        {
            return Task.FromResult<List<string>>(null);
        }
    }
}