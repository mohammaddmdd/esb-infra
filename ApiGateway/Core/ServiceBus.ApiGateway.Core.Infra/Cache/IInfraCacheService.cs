using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.Cache
{
    public interface IInfraCacheService: ICacheService
    {
        Task<bool> AddToSetAsync(string key, string value);
        Task<bool> RemoveFromSetMembersAsync(string key, string value, int tryCount = 0, int maxTryCount = 0);
        Task<List<string>> ExecuteAsync(string match, int tryCount = 0, int maxTryCount = 0);
        Task<bool> SetKeyExpireAsync(string keyName, TimeSpan expireTimeSpan, int tryCount = 0, int maxTryCount = 0);
        Task<string> GetStringWithoutLocalCache(string key, int tryCount = 0, int maxTryCount = 0);
        Task<string> GetStringByAnyType(string key, int tryCount = 0, int maxTryCount = 0);
        Task<long> StringIncrementAsync(string key, int tryCount = 0, int maxTryCount = 0);
        Task<bool> SetStringAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class;
    }
}