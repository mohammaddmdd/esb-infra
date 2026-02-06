using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class BusinessRuleTemplatePropOperator
    {
        public BusinessRuleTemplatePropOperator()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();

            BusinessRuleItems=new List<BusinessRuleItem>();
        }

        public Guid Id { get; set; }
        [ForeignKey("BusinessRuleTemplatePropType")]
        public Guid PropTypeId { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
        public BusinessRuleTemplateInputType InputType { get; set; }
        public BusinessRuleTemplatePropType BusinessRuleTemplatePropType { get; set; }
        public List<BusinessRuleItem> BusinessRuleItems { get; set; }
    }
}
