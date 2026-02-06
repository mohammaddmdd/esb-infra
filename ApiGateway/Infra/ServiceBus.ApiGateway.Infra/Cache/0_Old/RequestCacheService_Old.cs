//using Microsoft.Extensions.Logging;
//using Newtonsoft.Json;
//using ServiceBus.ApiGateway.Core.Business.Mediator;
//using ServiceBus.ApiGateway.Core.Business.Options;
//using ServiceBus.ApiGateway.Core.Infra.Cache;
//using StackExchange.Redis;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Threading.Tasks;

//namespace ServiceBus.ApiGateway.Infra.Cache
//{
//    public class RequestCacheService1 : IRequestCacheService
//    {
//        private readonly ILogger<RequestCacheService1> _logger;
//        private readonly RedisConfigurations _redisConfigurations;
//        private readonly RedisCacheConfigurations _redisCacheConfigurations;
//        private IRedisCacheProvider _redisCacheProvider;

//        public RequestCacheService1(IRedisCacheProvider redisCacheProvider, ILogger<RequestCacheService1> logger, RedisCacheConfigurations redisCacheConfigurations, RedisConfigurations redisConfigurations)
//        {
//            _logger = logger;

//            redisCacheProvider.ReconnectErrorThreshold = TimeSpan.FromMilliseconds(redisConfigurations.ReconnectErrorThreshold);
//            redisCacheProvider.ReconnectMinFrequency = TimeSpan.FromMilliseconds(redisConfigurations.ReconnectMinFrequency);

//            if (SystemSettings.RequestManagerOptions.EsbEnableCaching)
//                redisCacheProvider.Initialize(redisCacheConfigurations.Hosts);

//            _redisCacheProvider = redisCacheProvider;
//            _redisCacheConfigurations = redisCacheConfigurations;
//            _redisConfigurations = redisConfigurations;
//        }


//        public async Task<T> GetAsync<T>(string key, int tryCount = 0, int maxTryCount = 0) where T : class
//        {
//            T result = null;
//            try
//            {
//                var serializedObject = await _redisCacheProvider.Database.StringGetAsync(key);

//                if (serializedObject.HasValue)
//                    result = JsonConvert.DeserializeObject<T>(serializedObject);
//                _logger?.CallGetAsyncMethodFromCacheItem(key, result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception Get value from RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"GetAsync problem in Refresh RedisCacheItem Connection");
//                    return null;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await GetAsync<T>(key, tryCount, maxTryCount);
//            }
//            return result;
//        }

//        public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, int tryCount = 0, int maxTryCount = 0) where T : class
//        {
//            bool result;
//            try
//            {
//                _logger?.CallSetAsyncMethodFromCacheItem(key, expiry);
//                var serializedObject = value != null ? JsonConvert.SerializeObject(value) : string.Empty;
//                result = await _redisCacheProvider.Database.StringSetAsync(key, serializedObject, expiry);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception Set value in RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"SetAsync problem in Refresh RedisCacheItem Connection");
//                    return false;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await SetAsync<T>(key, value, expiry, tryCount, maxTryCount);
//            }

//            return result;
//        }

//        public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
//        {
//            bool result;
//            try
//            {
//                _logger?.CallSetAsyncMethodFromCacheItem(key, expiry);
//                var serializedObject = safeConversion ? value.ToSafeJson() : JsonConvert.SerializeObject(value);
//                result = await _redisCacheProvider.Database.StringSetAsync(key, serializedObject, expiry);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception Set value in Redis by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"SetAsync problem in Refresh RedisCacheItem Connection");
//                    return false;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await SetAsync<T>(key, value, expiry, tryCount, maxTryCount);
//            }

//            return result;
//        }

//        public async Task<bool> SetWithoutExpiryChangeAsync<T>(string key, T value, int tryCount = 0, int maxTryCount = 0) where T : class
//        {
//            _logger?.LogInformation($"SetWithoutExpiryChangeAsync. key: {key}, value: {value}");
//            bool result = false;
//            try
//            {
//                var serializedObject = JsonConvert.SerializeObject(value);
//                var expiry = _redisCacheProvider.Database.KeyTimeToLive(key);

//                if (expiry != null)
//                    result = await _redisCacheProvider.Database.StringSetAsync(key, serializedObject, expiry);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception SetWithoutExpiryChangeAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"SetWithoutExpiryChangeAsync problem in Refresh RedisCacheItem Connection");
//                    return false;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await SetWithoutExpiryChangeAsync<T>(key, value, tryCount, maxTryCount);
//            }

//            return result;
//        }

//        public async Task<bool> RemoveAsync(string key, int tryCount = 0, int maxTryCount = 0)
//        {
//            _logger?.CallRemoveAsyncMethodFromCacheItem(key);
//            bool result;
//            try
//            {
//                result = await _redisCacheProvider.Database.KeyDeleteAsync(key);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception RemoveAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"RemoveAsync problem in Refresh RedisCacheItem Connection");
//                    return false;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await RemoveAsync(key, tryCount, maxTryCount);
//            }
//            return result;
//        }

//        public async Task<bool> AddToSetAsync(string key, string value, int tryCount = 0, int maxTryCount = 0)
//        {
//            bool result;
//            try
//            {
//                result = await _redisCacheProvider.Database.SetAddAsync(key, value);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception AddToSetAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"AddToSetAsync problem in Refresh RedisCacheItem Connection");
//                    return false;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await AddToSetAsync(key, value, tryCount, maxTryCount);
//            }
//            return result;
//        }

//        public async Task<string[]> GetSetMembersAsync(string key, int tryCount = 0, int maxTryCount = 0)
//        {
//            string[] result;
//            try
//            {
//                var values = await _redisCacheProvider.Database.SetMembersAsync(key);
//                _logger?.CallGetSetMembersAsyncMethodFromCacheItem(key, values);
//                result = values.Select(v => (string)v).ToArray();
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception GetSetMembersAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"GetSetMembersAsync problem in Refresh RedisCacheItem Connection");
//                    return new string[0];
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await GetSetMembersAsync(key, tryCount, maxTryCount);
//            }
//            return result;
//        }

//        public async Task<bool> SetHashFieldAsync(string key, string hashField, string value, int tryCount = 0, int maxTryCount = 0)
//        {
//            bool result;
//            try
//            {
//                result = await _redisCacheProvider.Database.HashSetAsync(key, hashField, value);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception SetHashFieldAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"SetHashFieldAsync problem in Refresh RedisCacheItem Connection");
//                    return false;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await SetHashFieldAsync(key, hashField, value, tryCount, maxTryCount);
//            }
//            return result;
//        }

//        //to remove
//        public async Task SetHashAsync(string key, Dictionary<string, string> fileds, int tryCount = 0, int maxTryCount = 0)
//        {
//            try
//            {
//                var hashEntries = fileds.Select(pair => new HashEntry(pair.Key, pair.Value)).ToArray();
//                _logger?.CallSetHashAsyncMethodFromCacheItem(key, hashEntries);
//                await _redisCacheProvider.Database.HashSetAsync(key, hashEntries);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception SetHashAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"SetHashAsync problem in Refresh RedisCacheItem Connection");
//                    return;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                await SetHashAsync(key, fileds, tryCount, maxTryCount);
//            }
//        }

//        public async Task<Dictionary<string, string>> GetHashAsync(string key, int tryCount = 0, int maxTryCount = 0)
//        {
//            Dictionary<string, string> result;
//            try
//            {
//                var hashEntries = await _redisCacheProvider.Database.HashGetAllAsync(key);
//                result = hashEntries.ToDictionary<HashEntry, string, string>(hash => hash.Name, hash => hash.Value);
//                _logger?.CallGetHashAsyncMethodFromCacheItem(key, result);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception GetHashAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"GetHashAsync problem in Refresh RedisCacheItem Connection");
//                    return new Dictionary<string, string>();
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await GetHashAsync(key, tryCount, maxTryCount);
//            }

//            return result;
//        }

//        //to remove
//        public async Task HashIncrementAsync(string key, string field, int tryCount = 0, int maxTryCount = 0)
//        {
//            _logger?.CallHashIncrementAsyncMethodFromCacheItem(key, field);
//            try
//            {
//                await _redisCacheProvider.Database.HashIncrementAsync(key, field);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception HashIncrementAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"HashIncrementAsync problem in Refresh RedisCacheItem Connection");
//                    return;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                await HashIncrementAsync(key, field, tryCount, maxTryCount);
//            }
//        }

//        //to remove
//        public async Task SetTidAsync(string key, string value, TimeSpan expireTimeSpan, int tryCount = 0, int maxTryCount = 0)
//        {
//            try
//            {
//                await _redisCacheProvider.Database.StringSetAsync(key, value, expireTimeSpan);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception SetTidAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"SetTidAsync problem in Refresh RedisCacheItem Connection");
//                    return;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                await SetTidAsync(key, value, expireTimeSpan, tryCount, maxTryCount);
//            }
//        }

//        public async Task<bool> ValidateSepahTransactionId(string key, int expectedValue, int tryCount = 0, int maxTryCount = 0)
//        {
//            bool result = false;
//            try
//            {
//                if (!_redisCacheProvider.Database.KeyExists(key)) return false;

//                var tidValue = await _redisCacheProvider.Database.StringIncrementAsync(key);
//                if (tidValue != 0 && expectedValue == tidValue)
//                    result = true;
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception ValidateSepahTransactionId RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"ValidateSepahTransactionId problem in Refresh RedisCacheItem Connection");
//                    throw;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await ValidateSepahTransactionId(key, expectedValue, tryCount, maxTryCount);
//            }
//            return result;
//        }

//        public async Task<bool> IsAnyKey(string key, int tryCount = 0, int maxTryCount = 0)
//        {
//            bool result;
//            try
//            {
//                result = await _redisCacheProvider.Database.KeyExistsAsync(key);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception IsAnyKey RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"IsAnyKey problem in Refresh RedisCacheItem Connection");
//                    return false;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await IsAnyKey(key, tryCount, maxTryCount);
//            }
//            return result;
//        }

//        public async Task<int> IncrementKey(string key, int tryCount = 0, int maxTryCount = 0)
//        {
//            int result = -1;
//            try
//            {
//                var res = await _redisCacheProvider.Database.StringIncrementAsync(key);
//                result = Int32.Parse(res.ToString());
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception IncrementKey RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"IncrementKey problem in Refresh RedisCacheItem Connection");
//                    return -1;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await IncrementKey(key, tryCount, maxTryCount);
//            }
//            return result;
//        }

//        //to remove
//        public async Task<bool> DeleteKey(string key, int tryCount = 0, int maxTryCount = 0)
//        {
//            bool result;
//            try
//            {
//                result = await _redisCacheProvider.Database.KeyDeleteAsync(key);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception DeleteKey RedisCacheItem by key :{key} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"DeleteKey problem in Refresh RedisCacheItem Connection");
//                    return false;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await DeleteKey(key, tryCount, maxTryCount);
//            }
//            return result;
//        }


//        public async Task GetLock(string lockName, int tryCount = 0, int maxTryCount = 0)
//        {
//            try
//            {
//                while (await _redisCacheProvider.Database.StringIncrementAsync("Lock:" + lockName) > 1)
//                    await Task.Delay(1000);
//                await _redisCacheProvider.Database.StringSetAsync("Lock:" + lockName, 2, new TimeSpan(0, 0, 0, 15));
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception GetLock RedisCacheItem by lockName :{lockName} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"GetLock problem in Refresh RedisCacheItem Connection");
//                    return;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                await GetLock(lockName, tryCount, maxTryCount);
//            }
//        }

//        public async Task<bool> ReleaseLock(string lockName, int tryCount = 0, int maxTryCount = 0)
//        {
//            bool result;
//            try
//            {
//                return await _redisCacheProvider.Database.KeyDeleteAsync("Lock:" + lockName);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception ReleaseLock RedisCacheItem by lockName :{lockName} Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"ReleaseLock problem in Refresh RedisCacheItem Connection");
//                    return false;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await ReleaseLock(lockName, tryCount, maxTryCount);
//            }
//            return result;
//        }

//        public async Task<long> GetSequenceNumber(int tryCount = 0, int maxTryCount = 0)
//        {
//            long result;
//            try
//            {
//                result = _redisCacheProvider.Database.StringIncrement("SequenceNumber");

//                if ((result + 1).ToString().Length > 8)
//                {
//                    await GetLock("SequenceNumber");

//                    result = _redisCacheProvider.Database.StringIncrement("SequenceNumber");
//                    if ((result + 1).ToString().Length > 8)
//                    {
//                        _redisCacheProvider.Database.StringSet("SequenceNumber", 0);
//                        result = _redisCacheProvider.Database.StringIncrement("SequenceNumber");

//                        _logger.LogDebug("SequenceNumber counter is restarted;");
//                    }

//                    if (await ReleaseLock("SequenceNumber"))
//                        _logger.LogError("Error on release the SequenceNumber's lock");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception GetSequenceNumber RedisCacheItem Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"GetSequenceNumber problem in Refresh RedisCacheItem Connection");
//                    throw;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await GetSequenceNumber(tryCount, maxTryCount);
//            }

//            return result + 1;
//        }

//        public async Task<long> GetRefNumber(int tryCount = 0, int maxTryCount = 0)
//        {
//            long result;
//            try
//            {
//                result = _redisCacheProvider.Database.StringIncrement("RefNumber");

//                if ((result + 1).ToString().Length > 8)
//                {
//                    await GetLock("RefNumber");

//                    result = _redisCacheProvider.Database.StringIncrement("RefNumber");
//                    if ((result + 1).ToString().Length > 8)
//                    {
//                        _redisCacheProvider.Database.StringSet("RefNumber", 0);
//                        result = _redisCacheProvider.Database.StringIncrement("RefNumber");

//                        _logger.LogDebug("RefNumber counter is restarted;");
//                    }

//                    if (await ReleaseLock("RefNumber"))
//                        _logger.LogError("Error on release the RefNumber's lock");
//                }
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception GetRefNumber RedisCacheItem Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"GetRefNumber problem in Refresh RedisCacheItem Connection");
//                    throw;
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await GetRefNumber(tryCount, maxTryCount);
//            }

//            return result + 1;
//        }

//        public async Task<bool[]> BulkSetAsync(Dictionary<string, string> models, TimeSpan? expiry, int tryCount = 0, int maxTryCount = 0)
//        {
//            bool[] result;
//            try
//            {
//                _logger?.LogDebug("Start BulkSetAsync in Redis");
//                result = await Task.WhenAll(models.Select(pair => _redisCacheProvider.Database.StringSetAsync(pair.Key, pair.Value, expiry)).ToArray());
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, $@"Exception Bulk Set Async in RedisCacheItem Number of try: {tryCount++}");
//                maxTryCount = maxTryCount == 0 ? _redisConfigurations.RefreshConnectionRetryCount : maxTryCount;
//                if (tryCount >= maxTryCount)
//                {
//                    _logger.LogError($@"BulkSetAsync problem in Refresh RedisCacheItem Connection");
//                    return new bool[0];
//                }
//                if (ex is RedisException)
//                    _redisCacheProvider.RefreshConnection();
//                result = await BulkSetAsync(models, expiry, tryCount, maxTryCount);
//            }

//            return result;
//        }
//    }
//}