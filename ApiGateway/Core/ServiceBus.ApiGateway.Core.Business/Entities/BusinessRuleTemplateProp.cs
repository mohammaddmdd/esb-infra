using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class BusinessRuleTemplateProp 
    {
        public BusinessRuleTemplateProp()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
            BusinessRuleItems=new List<BusinessRuleItem>();
        }
        [Key]
        public Guid Id { get; set; }
        [ForeignKey("BusinessRuleTemplate")]
        public Guid BrtId { get; set; }
        [ForeignKey("BusinessRuleTemplatePropType")]
        public Guid PropTypeId { get; set; }
        public string PropName { get; set; }
        public string PropTitle { get; set; }

        public BusinessRuleTemplatePropType BusinessRuleTemplatePropType { get; set; }

        public BusinessRuleTemplate BusinessRuleTemplate { get; set; }

        public List<BusinessRuleItem> BusinessRuleItems { get; set; }
    }
}
