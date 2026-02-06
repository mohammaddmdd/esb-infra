using System;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class InvoiceItem : Entity
    {
        public int Id { get; set; }
        public int InvoiceId { get; set; }
        public Invoice Invoice { get; set; }
        public int SubscriptionApiId { get; set; }
        public SubscriptionApi SubscriptionApi { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int RequestCount { get; set; }
        public int Price { get; set; }
    }
}
