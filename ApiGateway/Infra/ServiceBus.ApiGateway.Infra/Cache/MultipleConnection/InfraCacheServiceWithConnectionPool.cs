using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.ConnectionPools;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Cache.CacheServices;
using ServiceBus.ApiGateway.Infra.ConnectionPools.ConnectionPools.LoadBalancedPool;
using ServiceBus.ApiGateway.Infra.ConnectionPools.Multiplexers;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using StackExchange.Redis;

namespace ServiceBus.ApiGateway.Infra.Cache.MultipleConnection
{
    public class InfraCacheServiceWithConnectionPool : InfraCacheServiceBase
    {
        private readonly IConnectionPool<InfraConnectionMultiPlexer> _redisConnectionPool;

        public InfraCacheServiceWithConnectionPool(ILogger<InfraCacheServiceWithConnectionPool> logger,
            RedisConfigurations redisConfigurations, IMemoryCache memCache,
            IConnectionPool<InfraConnectionMultiPlexer> redisConnectionPool, NodeControlManager nodeControlManager)
            : base(logger, redisConfigurations, memCache, nodeControlManager)
        {
            _redisConnectionPool = redisConnectionPool;
        }

        protected override IDatabase GetRedisDatabase()
        {
            try
            {
                return _redisConnectionPool.Get().Multiplexer.GetDatabase();

            }
            catch (CanNotConnectToTheResourceException)
            {
                if (RedisConfig.RejectRequestWhenRedisIsDown)
                    throw ServiceBusClientException.ErrorInSystemRequirements(RedisConfig.Hosts);

                return null;
            }
        }
    }
}