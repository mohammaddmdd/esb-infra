using System;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class SubscriptionApiPrice : Entity
    {
        public int Id { get; set; }
        public int SubscriptionApiId { get; set; }
        public SubscriptionApi SubscriptionApi { get; set; }
        public DateTime FromDate { get; set; }
        public int Price { get; set; }
    }
}
