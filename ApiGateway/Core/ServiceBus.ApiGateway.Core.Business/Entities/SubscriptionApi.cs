using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class SubscriptionApi : Entity
    {
        public SubscriptionApi()
        {
            SubscriptionApiRules = new List<SubscriptionApiRule>();
            BusinessRuleMaps = new List<BusinessRuleMap>();
        }

        public int Id { get; set; }
        public int SubscriptionId { get; set; }
        public int ModuleApiId { get; set; }
        public bool IsActive { get; set; }
        public Subscription Subscription { get; set; }
        public ModuleApi ModuleApi { get; set; }
        public List<SubscriptionApiRule> SubscriptionApiRules { get; set; }
        public List<RequestLog> RequestLogs { get; set; }
        public bool IsResponseSignMandatory { get; set; } = false;
        public bool IsRequestEncryptionMandatory { get; set; } = false;
        public bool IsResponseEncryptionMandatory { get; set; } = false;
        public int? Port { get; set; }
        public List<SubscriptionApiPrice> Prices { get; set; }
        public List<BusinessRuleMap> BusinessRuleMaps { get; set; }
    }
}
