using ServiceBus.ApiGateway.Business.Throttle;
using ServiceBus.ApiGateway.Core.Business.Throttle;

namespace External.Test.Unit.Infrastructure
{
    public class MockThrottleHandler : ThrottleHandler
    {
        public static MockCacheRepository Repository { get; set; }
        public MockThrottleHandler(IThrottleRepository throttleRepository) : base(throttleRepository)
        {
        }

        public static ThrottleHandler Initialize()
        {
            return new ThrottleHandler(Repository);
        }
    }

}
