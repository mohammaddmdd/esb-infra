using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.Cache.CacheServices;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using StackExchange.Redis;
using System;

namespace ServiceBus.ApiGateway.Infra.Cache.SingleConnection
{
    public class InfraCacheServiceWithSingleConnecion : InfraCacheServiceBase
    {
        private ISingleConnectionRedisProvider<IInfraCache> _redisProvider;
        public InfraCacheServiceWithSingleConnecion(ISingleConnectionRedisProvider<IInfraCache> redisProvider,
            ILogger<InfraCacheServiceWithSingleConnecion> logger, RedisConfigurations redisConfigurations, IMemoryCache memCache, NodeControlManager nodeControlManager)
            : base(logger, redisConfigurations, memCache, nodeControlManager)
        {
            redisProvider.ReconnectErrorThreshold = TimeSpan.FromMilliseconds(redisConfigurations.ReconnectErrorThreshold);
            redisProvider.ReconnectMinFrequency = TimeSpan.FromMilliseconds(redisConfigurations.ReconnectMinFrequency);
            redisProvider.Initialize(redisConfigurations.Hosts);
            _redisProvider = redisProvider;
        }
        protected override IDatabase GetRedisDatabase()
        {
            return _redisProvider.Database;
        }

        protected override void HandleRedisException()
        {
            _redisProvider.RefreshConnection();
        }
    }
}