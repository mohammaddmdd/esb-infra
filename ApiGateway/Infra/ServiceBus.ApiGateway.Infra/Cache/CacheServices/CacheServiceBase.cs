using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.Cache.Exceptions;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using StackExchange.Redis;

namespace ServiceBus.ApiGateway.Infra.Cache.CacheServices
{
	public abstract class CacheServiceBase : ICacheService
	{
		protected readonly ILogger Logger;
		protected readonly RedisConfigurations RedisConfig;
		private readonly NodeControlManager nodeControlManager;

		protected CacheServiceBase(ILogger logger, RedisConfigurations redisConfigurations, NodeControlManager nodeControlManager)
		{
			Logger = logger;
			RedisConfig = redisConfigurations;
			this.nodeControlManager = nodeControlManager;
		}

		public async Task<T> GetAsync<T>(string key, int tryCount = 0, int maxTryCount = 0) where T : class
		{
			T result = null;
			try
			{
				var serializedObject = await GetRedisDatabase().StringGetAsync(key);

				if (serializedObject.HasValue)
					result = JsonConvert.DeserializeObject<T>(serializedObject);
				Logger?.CallGetAsyncMethodFromCacheItem(key, result, RedisConfig.LogState);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception Get value from RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"GetAsync problem in Refresh RedisCacheItem Connection");
					return null;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await GetAsync<T>(key, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, int tryCount = 0, int maxTryCount = 0) where T : class
		{
			bool result;
			try
			{
				Logger?.CallSetAsyncMethodFromCacheItem(key, expiry, RedisConfig.LogState);
				var serializedObject = value != null ? JsonConvert.SerializeObject(value) : string.Empty;
				result = await GetRedisDatabase().StringSetAsync(key, serializedObject, expiry);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception Set value in RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"SetAsync problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await SetAsync(key, value, expiry, tryCount, maxTryCount);
			}

			return result;
		}

		public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
		{
			bool result;
			try
			{
				Logger?.CallSetAsyncMethodFromCacheItem(key, expiry, RedisConfig.LogState);
				var serializedObject = safeConversion ? value.ToSafeJson() : JsonConvert.SerializeObject(value);
				result = await GetRedisDatabase().StringSetAsync(key, serializedObject, expiry);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception Set value in Redis by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"SetAsync problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await SetAsync(key, value, expiry, tryCount, maxTryCount);
			}

			return result;
		}


		public async Task<bool> SetAsync<T>(string key, T value, TimeSpan? expiry, JsonSerializerSettings jsonSerializerSettings, int tryCount = 0, int maxTryCount = 0, bool safeConversion = false) where T : class
		{
			bool result;
			try
			{
				Logger?.CallSetAsyncMethodFromCacheItem(key, expiry, RedisConfig.LogState);
				var serializedObject = value != null ? JsonConvert.SerializeObject(value, jsonSerializerSettings) : string.Empty;
				result = await GetRedisDatabase().StringSetAsync(key, serializedObject, expiry);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception RecordMediatorData value in RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"SetAsync problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await SetAsync(key, value, expiry, jsonSerializerSettings, tryCount, maxTryCount);
			}

			return result;
		}

		public async Task<bool> SetNodeControlStateAsync<T>(string key, T value, TimeSpan? expiry, bool safeConversion = false, int tryCount = 0, int maxTryCount = 0) where T : class
		{
			bool result;
			try
			{
				var serializedObject = safeConversion ? value.ToSafeJson() : JsonConvert.SerializeObject(value);
				result = await GetRedisDatabase().StringSetAsync(key, serializedObject, expiry);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception Set value in Redis by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"SetAsync problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await SetAsync(key, value, expiry, tryCount, maxTryCount);
			}

			return result;
		}


		public async Task<bool> SetWithoutExpiryChangeAsync<T>(string key, T value, int tryCount = 0, int maxTryCount = 0) where T : class
		{
			Logger?.LogInformation($"SetWithoutExpiryChangeAsync. key: {key}, value: {value}");
			bool result = false;
			try
			{
				var serializedObject = JsonConvert.SerializeObject(value);
				var expiry = GetRedisDatabase().KeyTimeToLive(key);

				if (expiry != null)
					result = await GetRedisDatabase().StringSetAsync(key, serializedObject, expiry);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception SetWithoutExpiryChangeAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"SetWithoutExpiryChangeAsync problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await SetWithoutExpiryChangeAsync(key, value, tryCount, maxTryCount);
			}

			return result;
		}

		public async Task<bool> RemoveAsync(string key, int tryCount = 0, int maxTryCount = 0)
		{
			Logger?.CallRemoveAsyncMethodFromCacheItem(key);
			bool result;
			try
			{
				result = await GetRedisDatabase().KeyDeleteAsync(key);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception RemoveAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount + 5 : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"RemoveAsync problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await RemoveAsync(key, tryCount, maxTryCount);
			}
			Logger.LogInformation($"RemoveResult. Key: {key}, Res: {result}");
			return result;
		}

		public async Task<bool> AddToSetAsync(string key, string value, int tryCount = 0, int maxTryCount = 0)
		{
			bool result;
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
				Logger.LogError(ex, $@"Exception AddToSetAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"AddToSetAsync problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await AddToSetAsync(key, value, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task<string[]> GetSetMembersAsync(string key, int tryCount = 0, int maxTryCount = 0)
		{
			string[] result;
			try
			{
				var values = await GetRedisDatabase().SetMembersAsync(key);
				Logger?.CallGetSetMembersAsyncMethodFromCacheItem(key, values);
				result = values.Select(v => (string)v).ToArray();
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception GetSetMembersAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"GetSetMembersAsync problem in Refresh RedisCacheItem Connection");
					return new string[0];
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await GetSetMembersAsync(key, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task<bool> SetHashFieldAsync(string key, string hashField, string value, int tryCount = 0, int maxTryCount = 0)
		{
			bool result;
			try
			{
				result = await GetRedisDatabase().HashSetAsync(key, hashField, value);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception SetHashFieldAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"SetHashFieldAsync problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await SetHashFieldAsync(key, hashField, value, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task SetHashAsync(string key, Dictionary<string, string> fileds, int tryCount = 0, int maxTryCount = 0)
		{
			try
			{
				var hashEntries = fileds.Select(pair => new HashEntry(pair.Key, pair.Value)).ToArray();
				Logger?.CallSetHashAsyncMethodFromCacheItem(key, hashEntries);
				await GetRedisDatabase().HashSetAsync(key, hashEntries);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception SetHashAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"SetHashAsync problem in Refresh RedisCacheItem Connection");
					return;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				await SetHashAsync(key, fileds, tryCount, maxTryCount);
			}
		}

		public async Task<Dictionary<string, string>> GetHashAsync(string key, int tryCount = 0, int maxTryCount = 0)
		{
			Dictionary<string, string> result;
			try
			{
				var hashEntries = await GetRedisDatabase().HashGetAllAsync(key);
				result = hashEntries.ToDictionary<HashEntry, string, string>(hash => hash.Name, hash => hash.Value);
				Logger?.CallGetHashAsyncMethodFromCacheItem(key, result);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception GetHashAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"GetHashAsync problem in Refresh RedisCacheItem Connection");
					return new Dictionary<string, string>();
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await GetHashAsync(key, tryCount, maxTryCount);
			}

			return result;
		}

		public async Task HashIncrementAsync(string key, string field, int tryCount = 0, int maxTryCount = 0)
		{
			Logger?.CallHashIncrementAsyncMethodFromCacheItem(key, field);
			try
			{
				await GetRedisDatabase().HashIncrementAsync(key, field);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception HashIncrementAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"HashIncrementAsync problem in Refresh RedisCacheItem Connection");
					return;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				await HashIncrementAsync(key, field, tryCount, maxTryCount);
			}
		}

		public async Task SetTidAsync(string key, string value, TimeSpan expireTimeSpan, int tryCount = 0, int maxTryCount = 0)
		{
			try
			{
				await GetRedisDatabase().StringSetAsync(key, value, expireTimeSpan);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception SetTidAsync RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"SetTidAsync problem in Refresh RedisCacheItem Connection");
					return;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				await SetTidAsync(key, value, expireTimeSpan, tryCount, maxTryCount);
			}
		}

		public async Task<bool> ValidateSepahTransactionId(string key, int expectedValue, int tryCount = 0, int maxTryCount = 0)
		{
			bool result = false;
			try
			{
				if (!GetRedisDatabase().KeyExists(key)) return false;

				var tidValue = await GetRedisDatabase().StringIncrementAsync(key);
				if (tidValue != 0 && expectedValue == tidValue)
					result = true;
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception ValidateSepahTransactionId RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"ValidateSepahTransactionId problem in Refresh RedisCacheItem Connection");
					throw;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await ValidateSepahTransactionId(key, expectedValue, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task<bool> IsAnyKey(string key, int tryCount = 0, int maxTryCount = 0)
		{
			bool result;
			try
			{
				result = await GetRedisDatabase().KeyExistsAsync(key);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception IsAnyKey RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"IsAnyKey problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await IsAnyKey(key, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task<int> IncrementKey(string key, int tryCount = 0, int maxTryCount = 0)
		{
			int result = -1;
			try
			{
				var res = await GetRedisDatabase().StringIncrementAsync(key);
				result = int.Parse(res.ToString());
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception IncrementKey RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"IncrementKey problem in Refresh RedisCacheItem Connection");
					return -1;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await IncrementKey(key, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task<bool> DeleteKey(string key, int tryCount = 0, int maxTryCount = 0)
		{
			bool result;
			try
			{
				result = await GetRedisDatabase().KeyDeleteAsync(key);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception DeleteKey RedisCacheItem by key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"DeleteKey problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await DeleteKey(key, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task<bool> TryAcquiredAsync(string lockName, string lockValue, long ttlSecond = 120, int tryCount = 0, int maxTryCount = 0)
		{
			try
			{
				string lockKey = $"Acquire:{lockName}";
				var res = await GetRedisDatabase()
					.ScriptEvaluateAsync(@"
local rv=redis.call('get',KEYS[1]) 
if(redis.call('strlen',KEYS[1])==0) then return 'KeyNotFound' end 
if(rv==ARGV[1]) then 
    local re=redis.call('expire',KEYS[1],ARGV[2]) 
    if(re==1) then 
        rv=redis.call('get',KEYS[1]) 
        if(rv==ARGV[1]) then return 'OK' end 
    else return 'KeyNotFoundForExpire' 
end else return 'AnotherValue' end",
					keys: new RedisKey[] { lockKey },
					values: new RedisValue[] { lockValue, ttlSecond.ToString() });

				Logger.LogDebug($"TryAcquiredAsync result from lua: {res.ToString()}");

				if (res.ToString() == "OK") return true;
				if (res.ToString() == "AnotherValue") return false;

				var resNX = await GetRedisDatabase().ExecuteAsync("set", new object[] {
						lockKey,
						lockValue,
						"nx",
						"ex",
						ttlSecond.ToString()});

				Logger.LogDebug($"TryAcquiredAsync result from nx: {resNX.ToString()}");

				if (!resNX.IsNull) return true;

				return false;
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception TryAcquiredAsync RedisCacheItem by lockName :{lockName} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"TryAcquiredAsync problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				return await TryAcquiredAsync(lockName, lockValue, ttlSecond, tryCount, maxTryCount);
			}
		}

		public async Task GetLock(string lockName, int tryCount = 0, int maxTryCount = 0)
		{
			try
			{
				Logger.LogInformation($"Try to get lock. lockName: {lockName}");
				//while (await GetRedisDatabase().StringIncrementAsync("Lock:" + lockName) > 1)
				//    await Task.Delay(1000);
				//await GetRedisDatabase().StringSetAsync("Lock:" + lockName, 2, new TimeSpan(0, 0, 0, 15));

				bool isAcquired = false;
				while (!isAcquired)
				{
					var res = await GetRedisDatabase().ExecuteAsync("set", new object[] {
						$"Lock:{lockName}",
						$"{(nodeControlManager==null?"":nodeControlManager.GetNodeKey())}@@{DateTime.Now}",
						"nx",
						"px",
						"120000"});
					isAcquired = !res.IsNull;
					if (!isAcquired)
						await Task.Delay(1000);
				}

				Logger.LogInformation($"Key locked. lockName: {lockName}");
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception GetLock RedisCacheItem by lockName :{lockName} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"GetLock problem in Refresh RedisCacheItem Connection");
					return;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				await GetLock(lockName, tryCount, maxTryCount);
			}
		}
		public async Task<bool> TryAdd(string keyName, int ttl = 120000, int tryCount = 0, int maxTryCount = 0)
		{
			try
			{
				var res = await GetRedisDatabase().ExecuteAsync("set", new object[] {
						$"{keyName}",
						$"{(nodeControlManager==null?"":nodeControlManager.GetNodeKey())}@@{DateTime.Now}",
						"nx",
						"px",
						$"{ttl}"});
				return !res.IsNull;
			}
			catch (SystemRequirementsException ex)
			{
				Logger.LogError(ex, $@"SystemRequirementsException in TryAdd. keyName:{keyName}, tryCount: {tryCount++}.");
				return true;
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception TryAdd RedisCacheItem by lockName :{keyName} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"TryAdd problem in Refresh RedisCacheItem Connection");
					return true;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				return await TryAdd(keyName, tryCount, maxTryCount);
			}
		}
		public async Task GetLock(string lockName, long expireTime = 120000, int tryCount = 0, int maxTryCount = 0)
		{
			try
			{
				//while (await GetRedisDatabase().StringIncrementAsync("Lock:" + lockName) > 1)
				//    await Task.Delay(1000);
				//await GetRedisDatabase().StringSetAsync("Lock:" + lockName, 2, new TimeSpan(0, 0, 0, 15));
				Logger.LogInformation($"Try to get lock. lockName: {lockName}");

				bool isAcquired = false;
				while (!isAcquired)
				{
					var res = await GetRedisDatabase().ExecuteAsync("set", new object[] {
						$"Lock:{lockName}",
						$"{(nodeControlManager==null?"":nodeControlManager.GetNodeKey())}@@{DateTime.Now}",
						"nx",
						"px",
						expireTime.ToString()});
					isAcquired = !res.IsNull;
					if (!isAcquired)
						await Task.Delay(1000);
				}
				Logger.LogInformation($"Key locked. lockName: {lockName}");

			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception GetLock RedisCacheItem by lockName :{lockName} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"GetLock problem in Refresh RedisCacheItem Connection");
					return;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				await GetLock(lockName, expireTime, tryCount, maxTryCount);
			}
		}

		public async Task GetLockByValue(string lockName, string lockValue = "", long expireTime = 120000, int tryCount = 0, int maxTryCount = 0)
		{
			try
			{
				//while (await GetRedisDatabase().StringIncrementAsync("Lock:" + lockName) > 1)
				//    await Task.Delay(1000);
				//await GetRedisDatabase().StringSetAsync("Lock:" + lockName, 2, new TimeSpan(0, 0, 0, 15));
				Logger.LogInformation($"Try to get lock. lockName: {lockName}");

				bool isAcquired = false;
				while (!isAcquired)
				{
					var res = await GetRedisDatabase().ExecuteAsync("set", new object[] {
						$"Lock:{lockName}",
					   string.IsNullOrWhiteSpace(lockValue)? $"{(nodeControlManager==null?"":nodeControlManager.GetNodeKey())}@@{DateTime.Now}":lockValue,
						"nx",
						"px",
						expireTime.ToString()});
					isAcquired = !res.IsNull;
					if (!isAcquired)
						await Task.Delay(1000);
				}

				Logger.LogInformation($"Key locked. lockName: {lockName}");
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception GetLock RedisCacheItem by lockName :{lockName} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"GetLock problem in Refresh RedisCacheItem Connection");
					return;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				await GetLockByValue(lockName, lockValue, expireTime, tryCount, maxTryCount);
			}
		}

		public async Task<bool> ReleaseLock(string lockName, int tryCount = 0, int maxTryCount = 0)
		{
			bool result;
			try
			{
				Logger.LogInformation($"ReleaseLock. lockName: {lockName}");
				return await GetRedisDatabase().KeyDeleteAsync("Lock:" + lockName);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception ReleaseLock RedisCacheItem by lockName :{lockName} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"ReleaseLock problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await ReleaseLock(lockName, tryCount, maxTryCount);
			}
			return result;
		}



		public async Task<bool> ReleaseLockByValue(string lockName, string lockValue = "", int tryCount = 0, int maxTryCount = 0)
		{
			bool result;
			try
			{
				var key = await GetAsync<string>(lockName);
				Logger.LogInformation($"ReleaseLock. lockName: {key}, val: {lockValue}");
				if (key == lockValue)
					return await GetRedisDatabase().KeyDeleteAsync("Lock:" + lockName);
				else
					Logger.LogInformation($"ReleaseLockByValueNoDeleteKey key:{key} lockVal:{lockValue}");

				return true;
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception ReleaseLock RedisCacheItem by lockName :{lockName} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"ReleaseLock problem in Refresh RedisCacheItem Connection");
					return false;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await ReleaseLockByValue(lockName, lockValue, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task<long> GetSequenceNumber(int tryCount = 0, int maxTryCount = 0)
		{
			long result;
			try
			{
				result = GetRedisDatabase().StringIncrement("SequenceNumber");

				if ((result + 1).ToString().Length > 8)
				{
					await GetLock("SequenceNumber", tryCount, maxTryCount);

					result = GetRedisDatabase().StringIncrement("SequenceNumber");
					if ((result + 1).ToString().Length > 8)
					{
						GetRedisDatabase().StringSet("SequenceNumber", 0);
						result = GetRedisDatabase().StringIncrement("SequenceNumber");

						Logger.LogDebug("SequenceNumber counter is restarted;");
					}

					if (await ReleaseLock("SequenceNumber"))
						Logger.LogError("Error on release the SequenceNumber's lock");
				}
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception GetSequenceNumber RedisCacheItem Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"GetSequenceNumber problem in Refresh RedisCacheItem Connection");
					throw;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await GetSequenceNumber(tryCount, maxTryCount);
			}

			return result + 1;
		}

		public async Task<long> GetRefNumber(int tryCount = 0, int maxTryCount = 0)
		{
			long result;
			try
			{
				result = GetRedisDatabase().StringIncrement("RefNumber");

				if ((result + 1).ToString().Length > 8)
				{
					await GetLock("RefNumber", tryCount, maxTryCount);

					result = GetRedisDatabase().StringIncrement("RefNumber");
					if ((result + 1).ToString().Length > 8)
					{
						GetRedisDatabase().StringSet("RefNumber", 0);
						result = GetRedisDatabase().StringIncrement("RefNumber");

						Logger.LogDebug("RefNumber counter is restarted;");
					}

					if (await ReleaseLock("RefNumber"))
						Logger.LogError("Error on release the RefNumber's lock");
				}
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception GetRefNumber RedisCacheItem Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"GetRefNumber problem in Refresh RedisCacheItem Connection");
					throw;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await GetRefNumber(tryCount, maxTryCount);
			}

			return result + 1;
		}

		public async Task<bool[]> BulkSetAsync(Dictionary<string, string> models, TimeSpan? expiry, int tryCount = 0, int maxTryCount = 0)
		{
			bool[] result;
			try
			{
				Logger?.LogDebug("Start BulkSetAsync in Redis");
				result = await Task.WhenAll(models.Select(pair => GetRedisDatabase().StringSetAsync(pair.Key, pair.Value, expiry)).ToArray());
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception Bulk Set Async in RedisCacheItem Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"BulkSetAsync problem in Refresh RedisCacheItem Connection");
					return new bool[0];
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await BulkSetAsync(models, expiry, tryCount, maxTryCount);
			}

			return result;
		}

		public async Task<long> QueuePushAsync<T>(string key, List<T> values, int tryCount = 0, int maxTryCount = 0)
		{
			long result;
			try
			{
				string redisKey = $"RefQueue:{key}";
				var redisValues = Array.ConvertAll(values.ToArray(), item => (RedisValue)JsonConvert.SerializeObject(item));
				result = await GetRedisDatabase().ListRightPushAsync(redisKey, redisValues);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception QueuePush key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"QueuePush problem in Refresh Connection");
					return 0;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await QueuePushAsync(key, values, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task<T> QueuePopAsync<T>(string key, int tryCount = 0, int maxTryCount = 0)
		{
			T result = default;
			try
			{
				string redisKey = $"RefQueue:{key}";
				var serializedObject = await GetRedisDatabase().ListLeftPopAsync(redisKey);

				if (serializedObject.HasValue)
					result = JsonConvert.DeserializeObject<T>(serializedObject.ToString());
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception QueuePop key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"QueuePop problem in Refresh Connection");
					return default;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await QueuePopAsync<T>(key, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task<long> QueueLengthAsync(string key, int tryCount = 0, int maxTryCount = 0)
		{
			long result;
			try
			{
				result = await GetRedisDatabase().ListLengthAsync(key);
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception QueueLength key :{key} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"QueueLength problem in Refresh Connection");
					return default;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await QueueLengthAsync(key, tryCount, maxTryCount);
			}
			return result;
		}

		public async Task<T> ListGetByIndexAsync<T>(string key, long index, int tryCount = 0, int maxTryCount = 0)
		{
			T result = default;
			try
			{
				var serializedObject = await GetRedisDatabase().ListGetByIndexAsync($"RefQueue:{key}", index);

				if (serializedObject.HasValue)
					result = JsonConvert.DeserializeObject<T>(serializedObject.ToString());
			}
			catch (SystemRequirementsException ex)
			{
				throw ServiceBusClientException.ErrorInSystemRequirements(ex.Message);
			}
			catch (Exception ex)
			{
				Logger.LogError(ex, $@"Exception ListGetByIndex key :{key} index:{index} Number of try: {tryCount++}");
				maxTryCount = maxTryCount == 0 ? RedisConfig.RefreshConnectionRetryCount : maxTryCount;
				if (tryCount >= maxTryCount)
				{
					Logger.LogError($@"QueuePop problem in Refresh Connection");
					return default;
				}
				if (ex is RedisException || ex is RedisCommandException)
					HandleRedisException();
				result = await ListGetByIndexAsync<T>(key, tryCount, maxTryCount);
			}
			return result;
		}

		protected abstract IDatabase GetRedisDatabase();

		protected virtual void HandleRedisException() { }
	}
}