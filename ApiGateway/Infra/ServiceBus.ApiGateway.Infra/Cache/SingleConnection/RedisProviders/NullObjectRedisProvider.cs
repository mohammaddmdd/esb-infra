using ServiceBus.ApiGateway.Core.Infra.Cache;
using StackExchange.Redis;
using System;

namespace ServiceBus.ApiGateway.Infra.Cache.SingleConnection.RedisProviders
{
    public class NullObjectRedisProvider<T> : ISingleConnectionRedisProvider<T> where T : ICacheType
    {
        public TimeSpan ReconnectMinFrequency { set => _ = value; }
        public TimeSpan ReconnectErrorThreshold { set => _ = value; }

        public IDatabase Database => null;

        public void Initialize(string redisConnectionString, ConfigurationOptions config = null) { }

        public void RefreshConnection() { }
    }
}