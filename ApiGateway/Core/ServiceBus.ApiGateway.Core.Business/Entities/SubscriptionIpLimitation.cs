namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class SubscriptionIpLimitation : Entity
    {
        public int Id { get; set; }
        public int SubscriptionId { get; set; }
        public Subscription Subscription { get; set; }
        public string FromIpAddress { get; set; }
        public string ToIpAddress { get; set; }
    }
}
