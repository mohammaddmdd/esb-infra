using ServiceBus.ApiGateway.Core.Business.Options;

namespace UnitTest.Infrastructure
{
    public class MockRedisConfig : RedisConfigurations
    {
        public static RedisConfigurations intialize()
        {
            return MockSystemSetting.RedisConfigurations; 
        }
    }

}
