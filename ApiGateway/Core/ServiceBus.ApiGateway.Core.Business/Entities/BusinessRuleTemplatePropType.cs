using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class BusinessRuleTemplatePropType 
    {
        public BusinessRuleTemplatePropType()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
            BusinessRuleTemplatePropOperators = new List<BusinessRuleTemplatePropOperator>();
            BusinessRuleTemplateProps=new List<BusinessRuleTemplateProp>();
        }

        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public List<BusinessRuleTemplatePropOperator> BusinessRuleTemplatePropOperators { get; set; }
        public List<BusinessRuleTemplateProp> BusinessRuleTemplateProps { get; set; }

    }
}
