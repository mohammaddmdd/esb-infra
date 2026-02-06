using ServiceBus.ApiGateway.Core.Business.Options;

namespace Digital.Test.Unit.Infrastructure
{
    public class MockRedisConfig : RedisConfigurations
    {
        public static RedisConfigurations intialize()
        {
            return MockSystemSetting.RedisConfigurations; 
        }
    }

}
