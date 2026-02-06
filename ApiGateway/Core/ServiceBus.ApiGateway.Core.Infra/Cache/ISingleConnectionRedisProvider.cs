using StackExchange.Redis;
using System;

namespace ServiceBus.ApiGateway.Core.Infra.Cache
{
    public interface ICacheType { }

    public interface IRequestCache : ICacheType { }
    
    public interface IInfraCache : ICacheType { }


    public interface ISingleConnectionRedisProvider<T> where T : ICacheType
    {
        TimeSpan ReconnectMinFrequency { set; }
        TimeSpan ReconnectErrorThreshold { set; }
        IDatabase Database { get; }
        void Initialize(string redisConnectionString, ConfigurationOptions config = null);
        void RefreshConnection();
    }
}
