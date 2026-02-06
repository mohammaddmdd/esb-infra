using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class BusinessRuleTemplate 
    {
        public BusinessRuleTemplate()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
            BusinessRuleTemplateProps=new List<BusinessRuleTemplateProp>();
            BusinessRuleTemplateMediators=new List<BusinessRuleTemplateMediator>();
            BusinessRules=new List<BusinessRule>();
            BusinessRuleTemplatePropTypeMaps=new CustomList<BusinessRuleTemplatePropTypeMap>();
        }

        [Key]
        public Guid Id { get; set; }
        public string Title { get; set; }
        public RuleTemplateType RuleType { get; set; } = RuleTemplateType.Internal;
        public bool IsActive { get; set; }
        public bool WebServiceAccess { get; set; }

        public List<BusinessRuleTemplateProp> BusinessRuleTemplateProps { get; set; }
        public List<BusinessRuleTemplateMediator> BusinessRuleTemplateMediators { get; set; }
        public List<BusinessRule> BusinessRules { get; set; }
        public List<BusinessRuleTemplatePropTypeMap> BusinessRuleTemplatePropTypeMaps { get; set; }
    }
}
