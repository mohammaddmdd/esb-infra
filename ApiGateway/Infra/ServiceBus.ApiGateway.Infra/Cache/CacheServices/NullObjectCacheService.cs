using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Cache.CacheServices
{
    public class NullObjectCacheService : IInfraCacheService
    {
        public Task<T> GetAsync<T>(string key, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            return Task.FromResult<T>(null);
        }

        public Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            return Task.FromResult(true);
        }

        public Task<bool> SetWithoutExpiryChangeAsync<T>(string key, T value, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            return Task.FromResult(true);
        }

        public Task<bool> RemoveAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<bool> AddToSetAsync(string key, string value, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<string[]> GetSetMembersAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(new string[] { });
        }

        public Task<bool> SetHashFieldAsync(string key, string hashField, string value, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task SetHashAsync(string key, Dictionary<string, string> fields, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task HashIncrementAsync(string key, string field, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<Dictionary<string, string>> GetHashAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult<Dictionary<string, string>>(null);
        }

        public Task SetTidAsync(string key, string value, TimeSpan expireTimeSpan, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<bool> ValidateSepahTransactionId(string key, int expectedValue, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<bool> ValidateTransactionId(string key, int expectedValue, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        private static long _sequenceNumber = 0;
        private static Mutex _mutex = new Mutex();
        public async Task<long> GetSequenceNumber(int tryCount = 0, int maxTryCount = 0)
        {
            var res = ++_sequenceNumber;

            if (res.ToString().Length <= 8)
                return res;

            _mutex.WaitOne();

            if (res.ToString().Length > 8)
                _sequenceNumber = 0;

            res = ++_sequenceNumber;
            _mutex.ReleaseMutex();

            return res;
        }

        public async Task<long> GetRefNumber(int tryCount = 0, int maxTryCount = 0)
        {
            var res = ++_sequenceNumber;

            if (res.ToString().Length <= 8)
                return res;

            _mutex.WaitOne();

            if (res.ToString().Length > 8)
                _sequenceNumber = 0;

            res = ++_sequenceNumber;
            _mutex.ReleaseMutex();

            return res;
        }

        public Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            return Task.FromResult(true);
        }

        public Task<bool> IsAnyKey(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }
        public Task<int> IncrementKey(string key, int tryCount = 0, int maxTryCount = 0)
        {

            return Task.FromResult(new int());
        }
        public Task<bool> DeleteKey(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task GetLock(string lockName, int tryCount = 0, int maxTryCount = 0)
        {
            return null;
        }
        public Task<bool> ReleaseLock(string lockName, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<bool[]> BulkSetAsync(Dictionary<string, string> models, TimeSpan? expiry, int tryCount = 0, int maxTryCount = 0)
        {
            return null;
        }

        public Task<List<string>> ExecuteAsync(string match, int tryCount = 0, int maxTryCount = 0)
        {
            return null;
        }

        public Task<bool> SetKeyExpireAsync(string keyName, TimeSpan expireTimeSpan, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<string> GetStringWithoutLocalCache(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult<string>(null);
        }

        public Task<long> StringIncrementAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return null;
        }

        public Task<bool> SetStringAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            return Task.FromResult(true);
        }

        public Task<string> GetStringByAnyType(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult<string>(null);
        }

        public Task<bool> RemoveFromSetMembersAsync(string key, string value, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<bool> AddToSetAsync(string key, string value)
        {
            return Task.FromResult(true);
        }

        public Task<long> QueuePushAsync<T>(string key, List<T> values, int tryCount = 0, int maxTryCount = 0)
        {
            throw new NotImplementedException();
        }

        public Task<T> QueuePopAsync<T>(string key, int tryCount = 0, int maxTryCount = 0)
        {
            throw new NotImplementedException();
        }

        public Task<long> QueueLengthAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            throw new NotImplementedException();
        }

        public Task<T> ListGetByIndexAsync<T>(string key, long index, int tryCount = 0, int maxTryCount = 0)
        {
            throw new NotImplementedException();
        }    

        public Task<bool> ReleaseLockByValue(string lockName, string lockValue = "", int tryCount = 0, int maxTryCount = 0)
        {
            throw new NotImplementedException();
        }

        public Task GetLockByValue(string lockName, string lockValue = "", long expireTime = 120000, int tryCount = 0, int maxTryCount = 0)
        {
            throw new NotImplementedException();
        }

        public Task GetLock(string lockName, long expireTime = 120000, int tryCount = 0, int maxTryCount = 0)
        {
            throw new NotImplementedException();
        }

        public Task<bool> TryAcquiredAsync(string lockName, string lockValue, long expireTime = 120000, int tryCount = 0, int maxTryCount = 0)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SetNodeControlStateAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            throw new NotImplementedException();
        }

        public Task<bool> TryAdd(string keyName, int ttl = 120000, int tryCount = 0, int maxTryCount = 0)
        {
            throw new NotImplementedException();
        }
        public Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, JsonSerializerSettings jsonSerializerSettings, int tryCount = 0, int maxTryCount = 0, bool safeConversion = false) where T : class
        {
            throw new NotImplementedException();
        }
    }
}