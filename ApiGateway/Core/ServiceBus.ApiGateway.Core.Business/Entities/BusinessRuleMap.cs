using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class BusinessRuleMap
    {
        public BusinessRuleMap()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        public string Title { get; set; }
        public string GeneralError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public string SpecialError { get; set; }
        public DateTime InsertDate { get; set; }
        public bool IsActive { get; set; }
        public bool IsOriginal { get; set; }
        [ForeignKey("ModuleApi")]
        public int? ModuleApiId { get; set; }

        [ForeignKey("SubscriptionApi")]
        public int? SubscriptionApiId { get; set; }

        [ForeignKey("BusinessRule")]
        public Guid BusinessRuleId { get; set; }
        
        public ModuleApi ModuleApi { get; set; }
        public SubscriptionApi SubscriptionApi { get; set; }
        public BusinessRule BusinessRule { get; set; }

        public bool WebServiceAccess { get; set; }
    }
}
