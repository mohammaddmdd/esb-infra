using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Business.Throttle;
using ServiceBus.ApiGateway.Core.Business.Throttle;
using ServiceBus.ApiGateway.Infra.DataContext.EF;

namespace Digital.Test.Unit.Infrastructure
{
    public class MockSubscriptionThrottleService : SubscriptionThrottleService
    {
        public static MockThrottleHandler Handler { get; set; }
        private static ILogger<MockSubscriptionThrottleService> Log { get; set; }

        public MockSubscriptionThrottleService(IThrottleHandler throttleHandler, ILogger<MockSubscriptionThrottleService> Log) : base(throttleHandler, Log)
        {
        }
        public static SubscriptionThrottleService Initialize()
        {
            return new SubscriptionThrottleService(Handler, Log);
        }
    }

}
