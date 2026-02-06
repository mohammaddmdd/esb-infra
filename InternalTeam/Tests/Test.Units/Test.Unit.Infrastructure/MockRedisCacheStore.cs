using ServiceBus.ApiGateway.Core.Infra.Cache;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Test.Unit.Infrastructure
{
    public class MockRedisCacheStore : ICacheStore
    {
        public Task<bool> AddToSetAsync(string key, string value, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<bool> AddToSetAsync(string key, object value)
        {
            throw new NotImplementedException();
        }

        public Task<bool[]> BulkSetAsync(Dictionary<string, string> models, TimeSpan? expiry, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(new bool[1]);
        }

        public Task<bool> DeleteKey(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<List<string>> ExecuteAsync(string macth, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(new List<string>() { string.Empty });
        }

        public virtual Task<T> GetAsync<T>(string keyint, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            return Task.FromResult(default(T));
        }

        public Task<Dictionary<string, string>> GetHashAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(new Dictionary<string, string>());
        }

        public Task GetLock(string lockName, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.CompletedTask;
        }

        public Task<long> GetRefNumber(int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(long.MinValue);
        }

        public Task<long> GetSequenceNumber(int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(long.MinValue);
        }

        public Task<string[]> GetSetMembersAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(new string[1]);
        }

        public Task<List<T>> GetSetMembersAsync<T>(string key)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetStringByAnyType(string key, int tryCount = 0, int maxTryCount = 0)
        {
            throw new NotImplementedException();
        }

        public Task<string> GetStringWithoutLocalCache(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(string.Empty);
        }

        public Task HashIncrementAsync(string key, string field, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.CompletedTask;
        }

        public Task<int> IncrementKey(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(int.MinValue);
        }

        public Task<bool> IsAnyKey(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<bool> ReleaseLock(string lockName, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<bool> RemoveAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<bool> RemoveFromSetMembersAsync(string key, string value)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            return Task.FromResult(true);
        }

        public Task SetHashAsync(string key, Dictionary<string, string> fields, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.CompletedTask;
        }

        public Task<bool> SetHashFieldAsync(string key, string hashField, string value, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<bool> SetKeyExpireAsync(string keyName, TimeSpan expireTimeSpan, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }

        public Task<bool> SetStringAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            return Task.FromResult(true);
        }
        public Task SetTidAsync(string key, string value, TimeSpan expireTimeSpan, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.CompletedTask;
        }

        public Task<bool> SetWithoutExpiryChangeAsync<T>(string key, T value, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            return Task.FromResult(true);
        }

        public Task<long> StringIncrementAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(long.MinValue);
        }

        public Task<bool> ValidateSepahTransactionId(string key, int expectedValue, int tryCount = 0, int maxTryCount = 0)
        {
            return Task.FromResult(true);
        }


        //public MockRedisCacheStore(IRedisProvider redisProvider, ILogger<RedisCacheStore> logger
        //                            , RedisConfigurations redisConfigurations)
        //    : base(Provider, Log, Config, MemChache)
        //{
        //    Config = MockSystemSetting.RedisConfigurations;
        //}

        //public static RedisCacheStore Initialize()
        //{
        //    Log = new Mock<ILogger<RedisCacheStore>>().Object;
        //    Provider = new RedisProvider(new Mock<ILogger<RedisProvider>>().Object, MockSystemSetting.RedisConfigurations);
        //    Config = MockSystemSetting.RedisConfigurations;
        //    return new RedisCacheStore(Provider, Log, Config, MemChache);
        //}
    }
}
