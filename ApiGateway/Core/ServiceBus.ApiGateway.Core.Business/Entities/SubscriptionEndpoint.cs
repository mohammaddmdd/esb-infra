namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class SubscriptionEndpoint : Entity
    {
        public int Id { get; set; }
        public int Weight { get; set; }
        public bool IsActive { get; set; }
        public int SubscriptionId { get; set; }
        public Subscription Subscription { get; set; }
        public int ModuleEndPointId { get; set; }
        public ModuleEndPoint ModuleEndPoint { get; set; }
        public int Order { get; set; }
    }
}