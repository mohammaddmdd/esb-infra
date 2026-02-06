using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.Cache
{
    public interface IRequestCacheService : ICacheService
    {
        Task<List<string>> ExecuteAsync(string match, int tryCount = 0, int maxTryCount = 0);
        Task<string> GetStringByAnyType(string key, int tryCount = 0, int maxTryCount = 0);
    }
}