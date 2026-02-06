using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.Cache.CacheServices;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using StackExchange.Redis;
using System;

namespace ServiceBus.ApiGateway.Infra.Cache.SingleConnection
{
    public class RequestCacheServiceWithSingleConnection : RequestCacheServiceBase
    {
        private ISingleConnectionRedisProvider<IRequestCache> _redisCacheProvider;
        public RequestCacheServiceWithSingleConnection(ILogger<RequestCacheServiceWithSingleConnection> logger,
            RedisCacheConfigurations redisCacheConfigurations, RedisConfigurations redisConfigurations,
            ISingleConnectionRedisProvider<IRequestCache> redisCacheProvider, NodeControlManager nodeControlManager, bool fromDashboard = false)
            : base(logger, redisConfigurations, nodeControlManager)
        {
            _redisCacheProvider = redisCacheProvider;
            if (!fromDashboard)
            {
                if (!SystemSettings.RequestManagerOptions.EsbEnableCaching)
                    return;

                _redisCacheProvider.Initialize(redisCacheConfigurations.Hosts);
            }
            else
                _redisCacheProvider.Initialize(redisCacheConfigurations.Hosts);

            _redisCacheProvider.ReconnectErrorThreshold = TimeSpan.FromMilliseconds(redisConfigurations.ReconnectErrorThreshold);
            _redisCacheProvider.ReconnectMinFrequency = TimeSpan.FromMilliseconds(redisConfigurations.ReconnectMinFrequency);
        }

        protected override IDatabase GetRedisDatabase()
        {
            return _redisCacheProvider.Database;
        }
        protected override void HandleRedisException()
        {
            _redisCacheProvider.RefreshConnection();
        }
    }
}