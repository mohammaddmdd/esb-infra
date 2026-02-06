using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.ConnectionPools;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.Cache.CacheServices;
using ServiceBus.ApiGateway.Infra.Cache.SingleConnection;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Business.Cache;
using Newtonsoft.Json;

namespace ServiceBus.ApiGateway.Infra.Cache.MultipleConnection
{

    public interface ITimeCalculator
    {
        void SetRequestId(string requestId);
        (long, long) LogTotalTime();
    }

    public class TimeCalculator : ITimeCalculator
    {
        private string _requestId;
        private readonly ILogger<TimeCalculator> _logger;
        private readonly IBackendCacheServiceTimeCalculator _backendCacheServiceTimeCalculator;
        private readonly IRequestCacheServiceTimeCalculator _requestCacheServiceTimeCalculator;

        public TimeCalculator(IBackendCacheServiceTimeCalculator backendCacheServiceTimeCalculator,
            IRequestCacheServiceTimeCalculator requestCacheServiceTimeCalculator,
            ILogger<TimeCalculator> logger)
        {
            _backendCacheServiceTimeCalculator = backendCacheServiceTimeCalculator;
            _requestCacheServiceTimeCalculator = requestCacheServiceTimeCalculator;
            _logger = logger;
        }
        public void SetRequestId(string requestId)
        {
            _requestId = requestId;
        }

        public (long, long) LogTotalTime()
        {
            if (string.IsNullOrWhiteSpace(_requestId))
                return (0, 0);

            return (_backendCacheServiceTimeCalculator.GetTotalTime(), _requestCacheServiceTimeCalculator.GetTotalTime());
        }

    }

    public class RequestCacheService_WithConnectionPool_Decorator : RequestCache_WithTimeCalculator_Decorator
    {
        public RequestCacheService_WithConnectionPool_Decorator(RequestCacheServiceWithConnectionPool decoratee, IRequestCacheServiceTimeCalculator requestCacheServiceTimeCalculator)
            :base(decoratee, requestCacheServiceTimeCalculator) { }
        
    }

    public class RequestCacheServiceWith_WithSingleConnection_Decorator : RequestCache_WithTimeCalculator_Decorator
    {
        public RequestCacheServiceWith_WithSingleConnection_Decorator(RequestCacheServiceWithSingleConnection decoratee, IRequestCacheServiceTimeCalculator requestCacheServiceTimeCalculator)
            : base(decoratee, requestCacheServiceTimeCalculator) { }

    }


    public interface IRequestCacheServiceTimeCalculator
    {
        long GetTotalTime();
        void AddTime(long time);
    }

    public class RequestCacheServiceTimeCalculator : IRequestCacheServiceTimeCalculator
    {
        private long _elapsedInMilliseconds = 0;

        public long GetTotalTime()
        {
            return _elapsedInMilliseconds;
        }

        public void AddTime(long time)
        {
            _elapsedInMilliseconds += time;
        }
    }

    public abstract class RequestCache_WithTimeCalculator_Decorator : IRequestCacheService, ICacheService
    {
        private readonly IRequestCacheService _decoratee;
        private readonly IRequestCacheServiceTimeCalculator _timeCalculator;

        public RequestCache_WithTimeCalculator_Decorator(IRequestCacheService decoratee, IRequestCacheServiceTimeCalculator requestCacheServiceTimeCalculator)
        {
            _decoratee = decoratee;
            _timeCalculator = requestCacheServiceTimeCalculator;
        }



        public async Task<bool> AddToSetAsync(string key, string value, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.AddToSetAsync(key, value, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool[]> BulkSetAsync(Dictionary<string, string> models, TimeSpan? expiry, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.BulkSetAsync(models, expiry, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> DeleteKey(string key, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.DeleteKey(key, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<List<string>> ExecuteAsync(string match, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.ExecuteAsync(match, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<T> GetAsync<T>(string keyint, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetAsync<T>(keyint, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<Dictionary<string, string>> GetHashAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetHashAsync(key, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task GetLock(string lockName, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.GetLock(lockName, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task GetLock(string lockName, long expireTime = 120000, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.GetLock(lockName, expireTime, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task GetLockByValue(string lockName, string lockValue = "", long expireTime = 120000, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.GetLockByValue(lockName, lockValue, expireTime, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task<long> GetRefNumber(int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetRefNumber(tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<long> GetSequenceNumber(int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetSequenceNumber(tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<string[]> GetSetMembersAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetSetMembersAsync(key, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<string> GetStringByAnyType(string key, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.GetStringByAnyType(key, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task HashIncrementAsync(string key, string field, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.HashIncrementAsync(key, field, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task<int> IncrementKey(string key, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.IncrementKey(key, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> IsAnyKey(string key, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.IsAnyKey(key, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<T> ListGetByIndexAsync<T>(string key, long index, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.ListGetByIndexAsync<T>(key, index, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<long> QueueLengthAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.QueueLengthAsync(key, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<T> QueuePopAsync<T>(string key, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.QueuePopAsync<T>(key, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<long> QueuePushAsync<T>(string key, List<T> values, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.QueuePushAsync<T>(key, values, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> ReleaseLock(string lockName, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.ReleaseLock(lockName, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> ReleaseLockByValue(string lockName, string lockValue = "", int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.ReleaseLockByValue(lockName, lockValue, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> RemoveAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.RemoveAsync(key, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.SetAsync<T>(key, value, expiry, safeConversion, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, JsonSerializerSettings jsonSerializerSettings, int tryCount = 0, int maxTryCount = 0 , bool safeConversion = false) where T : class
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.SetAsync<T>(key, value , expiry, jsonSerializerSettings, tryCount, maxTryCount, safeConversion);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task SetHashAsync(string key, Dictionary<string, string> fields, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.SetHashAsync(key, fields, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task<bool> SetHashFieldAsync(string key, string hashField, string value, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result =  await _decoratee.SetHashFieldAsync(key, hashField, value, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> SetNodeControlStateAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.SetNodeControlStateAsync<T>(key, value, expiry, safeConversion, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task SetTidAsync(string key, string value, TimeSpan expireTimeSpan, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            await _decoratee.SetTidAsync(key, value, expireTimeSpan, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
        }

        public async Task<bool> SetWithoutExpiryChangeAsync<T>(string key, T value, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.SetWithoutExpiryChangeAsync<T>(key, value, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> TryAcquiredAsync(string lockName, string lockValue, long ttlSecond = 120, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.TryAcquiredAsync(lockName, lockValue, ttlSecond, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> TryAdd(string keyName, int ttl = 120000, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.TryAdd(keyName, ttl, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }

        public async Task<bool> ValidateSepahTransactionId(string key, int expectedValue, int tryCount = 0, int maxTryCount = 0)
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            var result = await _decoratee.ValidateSepahTransactionId(key, expectedValue, tryCount, maxTryCount);
            stopwatch.Stop();
            _timeCalculator.AddTime(stopwatch.ElapsedMilliseconds);
            return result;
        }
    }


    public class RequestCacheServiceWithConnectionPool : RequestCacheServiceBase
    {
        private readonly IConnectionPool<ServiceConnectionMultiPlexer> _redisConnectionPool;
        private readonly RedisCacheConfigurations _redisCacheConfigurations;
        public RequestCacheServiceWithConnectionPool(ILogger<RequestCacheServiceWithConnectionPool> logger, RedisCacheConfigurations redisCacheConfigurations,
            RedisConfigurations redisConfigurations, IConnectionPool<ServiceConnectionMultiPlexer> redisConnectionPool, NodeControlManager nodeControlManager)
            : base(logger, redisConfigurations, nodeControlManager)
        {
            _redisConnectionPool = redisConnectionPool;
            _redisCacheConfigurations = redisCacheConfigurations;
        }

        protected override IDatabase GetRedisDatabase()
        {
            try
            {
                return _redisConnectionPool.Get().Multiplexer.GetDatabase();
            }
            catch (CanNotConnectToTheResourceException)
            {
                if (_redisCacheConfigurations.RejectRequestWhenRedisIsDown)
                    throw ServiceBusClientException.ErrorInSystemRequirements(_redisCacheConfigurations.Hosts);

                return null;
            }
        }
    }
}