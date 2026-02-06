using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Infra.Cache;
using ServiceBus.ApiGateway.Infra.Cache;
using System;
using System.Collections.Generic;
using System.Text;

namespace External.Test.Unit.Infrastructure
{

    public class MockRequestCacheService : RequestCacheService
    {
        private static ILogger<RequestCacheService> Log { get; set; }
        private static RedisConfigurations Config { get; set; }
        public static IRedisCacheProvider Provider { get; set; }
        private static RedisCacheConfigurations ConfigCache { get; set; }

        public MockRequestCacheService(IRedisCacheProvider redisCacheProvider, ILogger<RequestCacheService> logger,
            RedisCacheConfigurations redisCacheConfigurations,
            RedisConfigurations redisConfigurations) : base(Provider, logger, ConfigCache, Config)
        {
            ConfigCache = redisCacheConfigurations;
            Config = redisConfigurations;
        }

        public static RequestCacheService Initialize()
        {
            Log = new Mock<ILogger<RequestCacheService>>().Object;
            Provider = new RedisCacheProvider(new Mock<ILogger<RedisCacheProvider>>().Object, MockSystemSetting.RedisCacheConfigurations, MockSystemSetting.RedisConfigurations);
            Config = MockSystemSetting.RedisConfigurations;
            ConfigCache = MockSystemSetting.RedisCacheConfigurations;
            return new RequestCacheService(Provider, Log, ConfigCache, Config);
        }

    }

}
