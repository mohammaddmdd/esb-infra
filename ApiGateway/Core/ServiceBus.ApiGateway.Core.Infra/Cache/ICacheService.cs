using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Infra.Cache
{
    public interface ICacheService
    {
        Task<T> GetAsync<T>(string keyint, int tryCount = 0, int maxTryCount = 0) where T : class;
        Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class;
        Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, JsonSerializerSettings jsonSerializerSettings, int tryCount = 0, int maxTryCount = 0, bool safeConversion = false) where T : class;
        Task<bool> SetNodeControlStateAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class;
        Task<bool> SetWithoutExpiryChangeAsync<T>(string key, T value, int tryCount = 0, int maxTryCount = 0) where T : class;
        Task<bool> RemoveAsync(string key, int tryCount = 0, int maxTryCount = 0);
        Task<bool> AddToSetAsync(string key, string value, int tryCount = 0, int maxTryCount = 0);
        Task<string[]> GetSetMembersAsync(string key, int tryCount = 0, int maxTryCount = 0);
        Task<bool> SetHashFieldAsync(string key, string hashField, string value, int tryCount = 0, int maxTryCount = 0);
        Task SetHashAsync(string key, Dictionary<string, string> fields, int tryCount = 0, int maxTryCount = 0);
        Task HashIncrementAsync(string key, string field, int tryCount = 0, int maxTryCount = 0);
        Task<Dictionary<string, string>> GetHashAsync(string key, int tryCount = 0, int maxTryCount = 0);
        Task SetTidAsync(string key, string value, TimeSpan expireTimeSpan, int tryCount = 0, int maxTryCount = 0);
        Task<bool> ValidateSepahTransactionId(string key, int expectedValue, int tryCount = 0, int maxTryCount = 0);
        Task<long> GetSequenceNumber(int tryCount = 0, int maxTryCount = 0);
        Task<long> GetRefNumber(int tryCount = 0, int maxTryCount = 0);
        Task<bool> IsAnyKey(string key, int tryCount = 0, int maxTryCount = 0);
        Task<int> IncrementKey(string key, int tryCount = 0, int maxTryCount = 0);
        Task<bool> DeleteKey(string key, int tryCount = 0, int maxTryCount = 0);
        Task<bool> TryAcquiredAsync(string lockName, string lockValue, long ttlSecond = 120, int tryCount = 0, int maxTryCount = 0);
        Task GetLock(string lockName, int tryCount = 0, int maxTryCount = 0);
        Task GetLock(string lockName, long expireTime = 120000, int tryCount = 0, int maxTryCount = 0);
        Task GetLockByValue(string lockName, string lockValue = "", long expireTime = 120000, int tryCount = 0, int maxTryCount = 0);
        Task<bool> ReleaseLock(string lockName, int tryCount = 0, int maxTryCount = 0);
        Task<bool> ReleaseLockByValue(string lockName, string lockValue = "", int tryCount = 0, int maxTryCount = 0);
        Task<bool[]> BulkSetAsync(Dictionary<string, string> models, TimeSpan? expiry, int tryCount = 0, int maxTryCount = 0);
        Task<long> QueuePushAsync<T>(string key, List<T> values, int tryCount = 0, int maxTryCount = 0);
        Task<T> QueuePopAsync<T>(string key, int tryCount = 0, int maxTryCount = 0);
        Task<long> QueueLengthAsync(string key, int tryCount = 0, int maxTryCount = 0);
        Task<T> ListGetByIndexAsync<T>(string key, long index, int tryCount = 0, int maxTryCount = 0);
        Task<bool> TryAdd(string keyName, int ttl = 120000, int tryCount = 0, int maxTryCount = 0);
    }
}