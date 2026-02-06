using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Endpoint
{
    public class EndPointClientConfigs
    {
        public string RequestUrl { get; set; }
        public int SubscriptionApiActionId { get; set; }
        public SubscriptionApiModel SubscriptionApi { get; set; }
    }
}
