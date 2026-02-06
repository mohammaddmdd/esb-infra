using ServiceBus.ApiGateway.Business.Throttle;
using ServiceBus.ApiGateway.Core.Business.Throttle;
using ServiceBus.ApiGateway.Infra.DataContext.EF;

namespace External.Test.Unit.Infrastructure
{
    public class MockSubscriptionThrottleService : SubscriptionThrottleService
    {
        public static MockThrottleHandler Handler { get; set; }
        public static MockServiceContext Context { get; set; }

        public MockSubscriptionThrottleService(IThrottleHandler throttleHandler, ServiceBusContext context) : base(throttleHandler, context)
        {
        }
        public static SubscriptionThrottleService Initialize()
        {
            return new SubscriptionThrottleService(Handler, Context);
        }
    }

}
