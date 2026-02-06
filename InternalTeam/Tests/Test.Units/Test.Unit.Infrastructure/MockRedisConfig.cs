using ServiceBus.ApiGateway.Core.Business.Options;

namespace Test.Unit.Infrastructure
{
    public class MockRedisConfig : RedisConfigurations
    {
        public static RedisConfigurations intialize()
        {
            return MockSystemSetting.RedisConfigurations; 
        }
    }

}
