using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Throttle
{
    public interface IThrottleRepository
    {
        Task<string> FirstOrDefaultAsync(string key);
        Task SaveAsync(string key, string value);
        Task RemoveAsync(string key);
        Task IncrementAsync(string key);
        Task<List<string>> GetKeysAsync(string match);
    }
}