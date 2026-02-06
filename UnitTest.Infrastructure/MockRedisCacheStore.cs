using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.Cache;
using System.Configuration;

namespace UnitTest.Infrastructure
{
    public class MockRedisCacheStore : RedisCacheStore
    {
        private static IRedisProvider Provider { get; set; }
        private static ILogger<RedisCacheStore> Log { get; set; }
        private static RedisConfigurations Config { get; set; }
        private static readonly IMemoryCache _memChache;

        public MockRedisCacheStore(IRedisProvider redisProvider, ILogger<RedisCacheStore> logger
                                    , RedisConfigurations redisConfigurations)
            : base(Provider, Log, Config, _memChache)
        {
            Config = MockSystemSetting.RedisConfigurations;
        }

        public static RedisCacheStore Initialize()
        {
            Log = new Mock<ILogger<RedisCacheStore>>().Object;
            Provider = new RedisProvider(new Mock<ILogger<RedisProvider>>().Object, MockSystemSetting.RedisConfigurations);
            Config = MockSystemSetting.RedisConfigurations;
            return new RedisCacheStore(Provider, Log, Config, _memChache);
        }


    }

}
