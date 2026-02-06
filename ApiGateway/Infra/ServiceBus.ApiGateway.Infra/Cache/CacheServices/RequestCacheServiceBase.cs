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
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Infra.Cache.CacheServices
{
    public abstract class RequestCacheServiceBase : CacheServiceBase, IRequestCacheService
    {
        protected RequestCacheServiceBase(ILogger logger, RedisConfigurations redisConfigurations, NodeControlManager nodeControlManager)
            : base(logger, redisConfigurations, nodeControlManager)
        {
        }

        public async Task<List<string>> ExecuteAsync(string match, int tryCount = 0, int maxTryCount = 0)
        {
            Logger.LogDebug($"Execute.match: {match}.");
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

        public async Task<string> GetStringByAnyType(string key, int tryCount = 0, int maxTryCount = 0)
        {
            Logger.LogDebug($"GetStringByAnyType.key: {key}.");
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

    }
}