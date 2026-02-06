using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using StackExchange.Redis;

namespace ServiceBus.ApiGateway.Infra.Cache.SingleConnection.RedisProviders
{
	public class InfraSingleConnectionRedisProvider : SingleConnectionRedisProviderBase<IInfraCache>
    {
        private readonly RedisConfigurations _redisConfigurations;

        public InfraSingleConnectionRedisProvider
            (ILogger<InfraSingleConnectionRedisProvider> logger, RedisConfigurations redisConfigurations)
            : base(logger) { _redisConfigurations = redisConfigurations; }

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
                Password = _redisConfigurations.Password
            };
        }
    }
}
