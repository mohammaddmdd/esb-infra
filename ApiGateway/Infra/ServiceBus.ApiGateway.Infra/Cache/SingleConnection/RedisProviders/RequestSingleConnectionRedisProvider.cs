using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using StackExchange.Redis;

namespace ServiceBus.ApiGateway.Infra.Cache.SingleConnection.RedisProviders
{
	public class RequestSingleConnectionRedisProvider : SingleConnectionRedisProviderBase<IRequestCache>
    {
        private readonly RedisCacheConfigurations _redisCacheConfigurations;
        private readonly RedisConfigurations _redisConfigurations;

        public RequestSingleConnectionRedisProvider(ILogger<RequestSingleConnectionRedisProvider> logger,
            RedisCacheConfigurations redisCacheConfigurations,
			RedisConfigurations redisConfigurations) : base(logger)
        {
            _redisCacheConfigurations = redisCacheConfigurations;
            _redisConfigurations = redisConfigurations;
        }

        protected override ConfigurationOptions CreateConfigurationOptions()
        {
            return new ConfigurationOptions
            {
                KeepAlive = _redisConfigurations.KeepAlive,
                AllowAdmin = true,
                AbortOnConnectFail = false,
                SyncTimeout = _redisConfigurations.SyncTimeout,
                AsyncTimeout = _redisConfigurations.AsyncTimeout,
                ConnectTimeout = _redisConfigurations.ConnectTimeout,
                ConnectRetry = _redisConfigurations.ConnectRetry,
                DefaultDatabase = _redisConfigurations.Database,
                ConfigCheckSeconds = _redisConfigurations.ConfigCheckInterval,
                Password = _redisCacheConfigurations.Password
            };
        }
    }
}
