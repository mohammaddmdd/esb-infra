using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.Cache.Exceptions;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Cache.CacheServices
{
    public abstract class InfraCacheServiceBase : CacheServiceBase, IInfraCacheService
    {
        private readonly IMemoryCache _memChache;

        protected InfraCacheServiceBase(ILogger logger, RedisConfigurations redisConfigurations, IMemoryCache memChache, NodeControlManager nodeControlManager) :
            base(logger, redisConfigurations, nodeControlManager)
        {
            _memChache = memChache;
        }

        public async Task<bool> RemoveFromSetMembersAsync(string key, string value, int tryCount = 0, int maxTryCount = 0)
        {
            var result = false;
            try
            {
                var res = await GetRedisDatabase().SetRemoveAsync(key, value);
                Logger.LogInformation($"RemoveFromSetMembers Finished. Res: {res}");
            }
            catch (SystemRequirementsException ex)
            {
                throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $@"Exception Execute Redis by key :{key} Number of try: {tryCount++}");
                maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount + 5 : maxTryCount;
                if (tryCount >= maxTryCount)
                {
                    Logger.LogError($@"Execute problem in Refresh Redis Connection");
                    return false;
                }
                if (ex is RedisException || ex is RedisCommandException)
                    HandleRedisException();
                result = await RemoveFromSetMembersAsync(key, value, tryCount, maxTryCount);
            }
            return result;
        }

        public async Task<List<string>> ExecuteAsync(string match, int tryCount = 0, int maxTryCount = 0)
        {
            Logger.LogTrace($"Execute.match: {match}.");
            var result = new List<string>();
            try
            {
                var endpoints = GetRedisDatabase().Multiplexer.GetEndPoints();
                foreach (var item in endpoints)
                {
                    Logger.LogInformation($"dns value : {item.ToString()} ");
                    var keys = GetRedisDatabase().Multiplexer.GetServer(item.ToString().Replace("Unspecified/", "")).Keys(pattern: match);
                    foreach (var _key in keys)
                        result.Add(_key);
                }

                return result.Distinct().ToList();
            }
            catch (SystemRequirementsException ex)
            {
                throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $@"Exception Execute Redis by macth :{match} Number of try: {tryCount++}");
                maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
                if (tryCount >= maxTryCount)
                {
                    Logger.LogError($@"Execute problem in Refresh Redis Connection");
                    return new List<string>();
                }
                if (ex is RedisException || ex is RedisCommandException)
                    HandleRedisException();
                result = await ExecuteAsync(match, tryCount, maxTryCount);
            }

            return result;
        }

        public async Task<bool> SetKeyExpireAsync(string keyName, TimeSpan expireTimeSpan, int tryCount = 0, int maxTryCount = 0)
        {
            Logger.LogTrace($"Try to SetKeyExpire keyName: {keyName} Time:{expireTimeSpan}.");
            bool result;
            try
            {
                result = await GetRedisDatabase().KeyExpireAsync(keyName, expireTimeSpan);
            }
            catch (SystemRequirementsException ex)
            {
                throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $@"Exception SetKeyExpire Redis by keyName :{keyName} Number of try: {tryCount++}");
                maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
                if (tryCount >= maxTryCount)
                {
                    Logger.LogError($@"SetKeyExpires problem in Refresh Redis Connection");
                    return false;
                }
                if (ex is RedisException || ex is RedisCommandException)
                    HandleRedisException();
                result = await SetKeyExpireAsync(keyName, expireTimeSpan, tryCount, maxTryCount);
            }
            Logger.LogTrace($"GetLock finished keyName: {keyName}.");

            return result;
        }

        public async Task<long> StringIncrementAsync(string key, int tryCount = 0, int maxTryCount = 0)
        {
            Logger.LogTrace($"StringIncrement.key: {key}.");
            long result;
            try
            {
                result = await GetRedisDatabase().StringIncrementAsync(key);
            }
            catch (SystemRequirementsException ex)
            {
                throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $@"Exception StringIncrement Redis by key :{key} Number of try: {tryCount++}");
                maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
                if (tryCount >= maxTryCount)
                {
                    Logger.LogError($@"StringIncrement problem in Refresh Redis Connection");
                    throw;
                }
                if (ex is RedisException || ex is RedisCommandException)
                    HandleRedisException();
                result = await StringIncrementAsync(key, tryCount, maxTryCount);
            }

            return result;
        }

        public async Task<bool> SetStringAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
        {
            bool result = false;
            try
            {
                //Logger?.CallSetAsyncMethodFromCacheStore(key, expiry);
                result = await GetRedisDatabase().StringSetAsync(key, value.ToSafeString(), expiry);
            }
            catch (SystemRequirementsException ex)
            {
                throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $@"Exception SetString value in Redis by key: {key}");
            }

            return result;
        }

        public async Task<string> GetStringWithoutLocalCache(string key, int tryCount = 0, int maxTryCount = 0)
        {
            Logger.LogTrace($"GetStringWithoutLocalCache.key: {key}.");
            string result;
            try
            {
                result = await GetRedisDatabase().StringGetAsync(key);
                Logger?.CallGetAsyncMethodFromCacheStore(key, result);
            }
            catch (SystemRequirementsException ex)
            {
                throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $@"Exception GetStringWithoutLocalCache value from Redis by key :{key} Number of try: {tryCount++}");
                maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
                if (tryCount >= maxTryCount)
                {
                    Logger.LogError($@"GetStringWithoutLocalCache problem in Refresh Redis Connection");
                    return null;
                }
                if (ex is RedisException || ex is RedisCommandException)
                    HandleRedisException();
                result = await GetStringWithoutLocalCache(key, tryCount, maxTryCount);
            }
            return result;
        }

        public async Task<string> GetStringByAnyType(string key, int tryCount = 0, int maxTryCount = 0)
        {
            Logger.LogTrace($"GetStringByAnyType.key: {key}.");
            string result;
            try
            {
                var keyType = await GetRedisDatabase().KeyTypeAsync(key);
                if (keyType == RedisType.Set)
                {
                    var valArr = await GetRedisDatabase().SetMembersAsync(key);
                    result = valArr?.Select(m => m.ToString()).ToSafeJson();
                }
                else
                    result = await GetRedisDatabase().StringGetAsync(key);

                Logger?.CallGetAsyncMethodFromCacheStore(key, result);
            }
            catch (SystemRequirementsException ex)
            {
                throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $@"Exception GetStringByAnyType value from Redis by key :{key} Number of try: {tryCount++}");
                maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
                if (tryCount >= maxTryCount)
                {
                    Logger.LogError($@"GetStringByAnyType problem in Refresh Redis Connection");
                    return null;
                }
                if (ex is RedisException || ex is RedisCommandException)
                    HandleRedisException();
                result = await GetStringByAnyType(key, tryCount, maxTryCount);
            }
            return result;
        }

        public async Task<bool> AddToSetAsync(string key, string value)
        {
            bool result = false;
            try
            {
                result = await GetRedisDatabase().SetAddAsync(key, value);
            }
            catch (SystemRequirementsException ex)
            {
                throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, $@"Exception AddToSetAsync Redis by key :{key}.");
            }
            return result;
        }

        //public async Task<List<T>> GetSetMembersAsync<T>(string key)
        //{
        //    List<T> result = new List<T>();
        //    try
        //    {
        //        var values = await GetRedisDatabase().SetMembersAsync(key);
        //        result = values?.Select(a => JsonConvert.DeserializeObject<T>(a))?.ToList() ?? new List<T>();

        //        Logger?.CallGetSetMembersAsyncMethodFromCacheStore(key, values);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception GetSetMembersAsync Redis by key :{key}.");
        //    }
        //    return result;
        //}



        //protected abstract IDatabase GetRedisDataBase();
        //protected virtual void HandleRedisException() { }


        //public async Task<string[]> GetSetMembersAsync(string key, int tryCount = 0, int maxTryCount = 0)
        //{
        //    string[] result;
        //    try
        //    {
        //        var database = GetRedisDataBase();
        //        var values = await database.SetMembersAsync(key);
        //        Logger?.CallGetSetMembersAsyncMethodFromCacheStore(key, values);
        //        result = values.Select(v => (string)v).ToArray();
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception GetSetMembersAsync Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"GetSetMembersAsync problem in Refresh Redis Connection");
        //            return new string[0];
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await GetSetMembersAsync(key, tryCount, maxTryCount);
        //    }
        //    return result;
        //}

        //public async Task<bool> SetHashFieldAsync(string key, string hashField, string value, int tryCount = 0, int maxTryCount = 0)
        //{
        //    bool result;
        //    try
        //    {
        //        result = GetRedisDatabase().HashSetAsync(key, hashField, value);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception SetHashFieldAsync Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"SetHashFieldAsync problem in Refresh Redis Connection");
        //            return false;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await SetHashFieldAsync(key, hashField, value, tryCount, maxTryCount);
        //    }
        //    return result;
        //}

        //public async Task SetHashAsync(string key, Dictionary<string, string> fileds, int tryCount = 0, int maxTryCount = 0)
        //{
        //    try
        //    {
        //        var hashEntries = fileds.Select(pair => new HashEntry(pair.Key, pair.Value)).ToArray();
        //        Logger?.CallSetHashAsyncMethodFromCacheStore(key, hashEntries);
        //        GetRedisDatabase().HashSetAsync(key, hashEntries);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception SetHashAsync Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"SetHashAsync problem in Refresh Redis Connection");
        //            return;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        await SetHashAsync(key, fileds, tryCount, maxTryCount);
        //    }
        //}

        //public async Task<Dictionary<string, string>> GetHashAsync(string key, int tryCount = 0, int maxTryCount = 0)
        //{
        //    Logger.LogDebug($"GetHashFromRedisStart.key: {key}.");
        //    Dictionary<string, string> result;
        //    try
        //    {
        //        var hashEntries = GetRedisDatabase().HashGetAllAsync(key);
        //        result = hashEntries.ToDictionary<HashEntry, string, string>(hash => hash.Name, hash => hash.Value);
        //        Logger?.CallGetHashAsyncMethodFromCacheStore(key, result);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception GetHashAsync Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"GetHashAsync problem in Refresh Redis Connection");
        //            return new Dictionary<string, string>();
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await GetHashAsync(key, tryCount, maxTryCount);
        //    }

        //    return result;
        //}

        //public async Task HashIncrementAsync(string key, string field, int tryCount = 0, int maxTryCount = 0)
        //{
        //    Logger?.CallHashIncrementAsyncMethodFromCacheStore(key, field);
        //    try
        //    {
        //        GetRedisDatabase().HashIncrementAsync(key, field);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception HashIncrementAsync Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"HashIncrementAsync problem in Refresh Redis Connection");
        //            return;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        await HashIncrementAsync(key, field, tryCount, maxTryCount);
        //    }
        //}

        //public async Task SetTidAsync(string key, string value, TimeSpan expireTimeSpan, int tryCount = 0, int maxTryCount = 0)
        //{
        //    try
        //    {
        //        GetRedisDatabase().StringSetAsync(key, value, expireTimeSpan);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception SetTidAsync Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"SetTidAsync problem in Refresh Redis Connection");
        //            return;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        await SetTidAsync(key, value, expireTimeSpan, tryCount, maxTryCount);
        //    }
        //}

        //public async Task<bool> ValidateSepahTransactionId(string key, int expectedValue, int tryCount = 0, int maxTryCount = 0)
        //{
        //    bool result = false;
        //    try
        //    {
        //        if (!GetRedisDataBase().KeyExists(key)) return false;

        //        var tidValue = GetRedisDatabase().StringIncrementAsync(key);
        //        if (tidValue != 0 && expectedValue == tidValue)
        //            result = true;
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception ValidateSepahTransactionId Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"ValidateSepahTransactionId problem in Refresh Redis Connection");
        //            throw;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await ValidateSepahTransactionId(key, expectedValue, tryCount, maxTryCount);
        //    }
        //    return result;
        //}

        //public async Task<bool> IsAnyKey(string key, int tryCount = 0, int maxTryCount = 0)
        //{
        //    bool result;
        //    try
        //    {
        //        result = GetRedisDatabase().KeyExistsAsync(key);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception IsAnyKey Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"IsAnyKey problem in Refresh Redis Connection");
        //            return false;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await IsAnyKey(key, tryCount, maxTryCount);
        //    }
        //    return result;
        //}

        //public async Task<int> IncrementKey(string key, int tryCount = 0, int maxTryCount = 0)
        //{
        //    int result = -1;
        //    try
        //    {
        //        var res = GetRedisDatabase().StringIncrementAsync(key);
        //        result = Int32.Parse(res.ToString());
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception IncrementKey Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"IncrementKey problem in Refresh Redis Connection");
        //            return -1;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await IncrementKey(key, tryCount, maxTryCount);
        //    }
        //    return result;
        //}

        //public async Task<bool> DeleteKey(string key, int tryCount = 0, int maxTryCount = 0)
        //{
        //    bool result;
        //    try
        //    {
        //        result = GetRedisDatabase().KeyDeleteAsync(key);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception DeleteKey Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"DeleteKey problem in Refresh Redis Connection");
        //            return false;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await DeleteKey(key, tryCount, maxTryCount);
        //    }
        //    return result;
        //}

        //public async Task GetLock(string lockName, int tryCount = 0, int maxTryCount = 0)
        //{
        //    Logger.LogDebug($"Try to GetLock. lockName: {lockName}.");
        //    try
        //    {
        //        while (GetRedisDatabase().StringIncrementAsync("Lock:" + lockName) > 1)
        //            await Task.Delay(1000);
        //        GetRedisDatabase().StringSetAsync("Lock:" + lockName, 2, new TimeSpan(0, 0, 2, 0));
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception GetLock Redis by lockName :{lockName} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"GetLock problem in Refresh Redis Connection");
        //            return;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        await GetLock(lockName, tryCount, maxTryCount);
        //    }
        //    Logger.LogDebug($"GetLock finished. lockName: {lockName}.");

        //}

        //public async Task<bool> ReleaseLock(string lockName, int tryCount = 0, int maxTryCount = 0)
        //{
        //    bool result;
        //    try
        //    {
        //        return GetRedisDatabase().KeyDeleteAsync("Lock:" + lockName);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception ReleaseLock Redis by lockName :{lockName} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"ReleaseLock problem in Refresh Redis Connection");
        //            return false;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await ReleaseLock(lockName, tryCount, maxTryCount);
        //    }
        //    return result;
        //}

        //public async Task<long> GetSequenceNumber(int tryCount = 0, int maxTryCount = 0)
        //{
        //    long result;
        //    try
        //    {
        //        result = GetRedisDataBase().StringIncrement("SequenceNumber");

        //        if ((result + 1).ToString().Length > 8)
        //        {
        //            await GetLock("SequenceNumber");

        //            result = GetRedisDataBase().StringIncrement("SequenceNumber");
        //            if ((result + 1).ToString().Length > 8)
        //            {
        //                GetRedisDataBase().StringSet("SequenceNumber", 0);
        //                result = GetRedisDataBase().StringIncrement("SequenceNumber");

        //                Logger.LogDebug("SequenceNumber counter is restarted;");
        //            }

        //            if (await ReleaseLock("SequenceNumber"))
        //                Logger.LogError("Error on release the SequenceNumber's lock");
        //        }
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception GetSequenceNumber Redis Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"GetSequenceNumber problem in Refresh Redis Connection");
        //            throw;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await GetSequenceNumber(tryCount, maxTryCount);
        //    }

        //    return result + 1;
        //}

        //public async Task<long> GetRefNumber(int tryCount = 0, int maxTryCount = 0)
        //{
        //    long result;
        //    try
        //    {
        //        result = GetRedisDataBase().StringIncrement("RefNumber");

        //        if ((result + 1).ToString().Length > 8)
        //        {
        //            await GetLock("RefNumber");

        //            result = GetRedisDataBase().StringIncrement("RefNumber");
        //            if ((result + 1).ToString().Length > 8)
        //            {
        //                GetRedisDataBase().StringSet("RefNumber", 0);
        //                result = GetRedisDataBase().StringIncrement("RefNumber");

        //                Logger.LogDebug("RefNumber counter is restarted;");
        //            }

        //            if (await ReleaseLock("RefNumber"))
        //                Logger.LogError("Error on release the RefNumber's lock");
        //        }
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception GetRefNumber Redis Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"GetRefNumber problem in Refresh Redis Connection");
        //            throw;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await GetRefNumber(tryCount, maxTryCount);
        //    }

        //    return result + 1;
        //}

        //public async Task<bool[]> BulkSetAsync(Dictionary<string, string> models, TimeSpan? expiry, int tryCount = 0, int maxTryCount = 0)
        //{
        //    bool[] result;
        //    try
        //    {
        //        Logger?.LogDebug("Start BulkSetAsync in Redis");
        //        result = await Task.WhenAll(models.Select(pair => GetRedisDataBase().StringSetAsync(pair.Key, pair.Value, expiry)).ToArray());
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception Bulk Set Async in Redis Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"BulkSetAsync problem in Refresh Redis Connection");
        //            return new bool[0];
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await BulkSetAsync(models, expiry, tryCount, maxTryCount);
        //    }

        //    return result;
        //}

        //public async Task<T> GetAsync<T>(string key, int tryCount = 0, int maxTryCount = 0) where T : class
        //{
        //    T result = null;
        //    try
        //    {
        //        RedisValue serializedObject = RedisValue.Null;
        //        if (RedisConfig.EnableLocalCache)
        //            serializedObject = _memChache.Get<RedisValue>(key);

        //        var getFromRedis = false;
        //        if (!serializedObject.HasValue)
        //        {
        //            serializedObject = GetRedisDatabase().StringGetAsync(key);
        //            getFromRedis = true;
        //        }

        //        if (serializedObject.HasValue)
        //        {
        //            result = JsonConvert.DeserializeObject<T>(serializedObject);
        //            if (getFromRedis && RedisConfig.EnableLocalCache)
        //                _memChache.Set<RedisValue>(key, serializedObject, TimeSpan.FromMilliseconds(RedisConfig.LocalCacheExpiry));
        //        }
        //        Logger?.CallGetAsyncMethodFromCacheStore(key, result);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception Get value from Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"GetAsync problem in Refresh Redis Connection");
        //            return null;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await GetAsync<T>(key, tryCount, maxTryCount);
        //    }
        //    return result;
        //}
        //public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, int tryCount = 0, int maxTryCount = 0) where T : class
        //{
        //    bool result = false;
        //    try
        //    {

        //        Logger?.CallSetAsyncMethodFromCacheStore(key, expiry);
        //        var serializedObject = value != null ? JsonConvert.SerializeObject(value) : string.Empty;
        //        result = GetRedisDatabase().StringSetAsync(key, serializedObject, expiry);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception Set value in Redis by key: {key}");
        //    }

        //    return result;
        //}

        //public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
        //{
        //    bool result = false;
        //    try
        //    {
        //        Logger?.CallSetAsyncMethodFromCacheStore(key, expiry);
        //        var serializedObject = safeConversion ? value.ToSafeJson() : JsonConvert.SerializeObject(value, new JsonSerializerSettings()
        //        {
        //            ReferenceLoopHandling = ReferenceLoopHandling.Ignore
        //        });
        //        result = GetRedisDatabase().StringSetAsync(key, serializedObject, expiry);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception Set value in Redis by key: {key}");
        //    }

        //    return result;
        //}

        //public async Task<bool> SetWithoutExpiryChangeAsync<T>(string key, T value, int tryCount = 0, int maxTryCount = 0) where T : class
        //{
        //    Logger?.LogInformation($"SetWithoutExpiryChangeAsync. key: {key}, value: {value}");
        //    bool result = false;
        //    try
        //    {
        //        var serializedObject = JsonConvert.SerializeObject(value);
        //        var expiry = GetRedisDataBase().KeyTimeToLive(key);

        //        if (expiry != null)
        //            result = GetRedisDatabase().StringSetAsync(key, serializedObject, expiry);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception SetWithoutExpiryChangeAsync Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"SetWithoutExpiryChangeAsync problem in Refresh Redis Connection");
        //            return false;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await SetWithoutExpiryChangeAsync<T>(key, value, tryCount, maxTryCount);
        //    }

        //    return result;
        //}

        //public async Task<bool> RemoveAsync(string key, int tryCount = 0, int maxTryCount = 0)
        //{
        //    Logger?.CallRemoveAsyncMethodFromCacheStore(key);
        //    bool result;
        //    try
        //    {
        //        GetRedisDatabase().KeyExpireAsync(key, TimeSpan.FromSeconds(1));
        //        result = GetRedisDatabase().KeyDeleteAsync(key);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception SetWithoutExpiryChangeAsync Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"RemoveAsync problem in Refresh Redis Connection");
        //            return false;
        //        }
        //        if (ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await RemoveAsync(key, tryCount, maxTryCount);
        //    }
        //    return result;
        //}

        //public async Task<bool> AddToSetAsync(string key, string value, int tryCount = 0, int maxTryCount = 0)
        //{
        //    bool result;
        //    try
        //    {
        //        result = GetRedisDatabase().SetAddAsync(key, value);
        //    }
        //    catch (SystemRequirementsException ex)
        //    {
        //        throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
        //    }
        //    catch (Exception ex)
        //    {
        //        Logger.LogError(ex, $@"Exception AddToSetAsync Redis by key :{key} Number of try: {tryCount++}");
        //        maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
        //        if (tryCount >= maxTryCount)
        //        {
        //            Logger.LogError($@"AddToSetAsync problem in Refresh Redis Connection");
        //            return false;
        //        }
        //        if (ex is RedisException || ex is RedisCommandException)
        //            HandleRedisException();
        //        result = await AddToSetAsync(key, value, tryCount, maxTryCount);
        //    }
        //    return result;
        //}

    }
}