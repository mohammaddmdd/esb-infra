using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class SubscriptionApiRule : Entity
    {
        public int Id { get; set; }
        public int SubscriptionApiId { get; set; }
        public int? CallsCount { get; set; }
        public RulePeriodType PeriodType { get; set; }
        public SubscriptionApi SubscriptionApi { get; set; }
    }
}