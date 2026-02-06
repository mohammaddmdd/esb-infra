using Microsoft.Extensions.Logging;
using Moq;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Infra.Cache;

namespace External.Test.Unit.Infrastructure
{
    public class MockRedisProvider : RedisProvider
    {
        private static ILogger<RedisProvider> Log { get; set; }
        private static RedisConfigurations Config { get; set; }

        public MockRedisProvider()
            : base(Log, Config)
        {
            Log = new Mock<ILogger<RedisProvider>>().Object;
            Config = MockSystemSetting.RedisConfigurations; 

        }

        public static RedisProvider Initalize()
        {
            Log = new Mock<ILogger<RedisProvider>>().Object;
            Config = MockSystemSetting.RedisConfigurations; 
            return new RedisProvider(Log, Config);
        }
    }

}
