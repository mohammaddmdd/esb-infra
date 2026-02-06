using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class BusinessRuleTemplatePropTypeMap
    {
        public BusinessRuleTemplatePropTypeMap()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }
        [Key]
        public Guid Id { get; set; }
        [ForeignKey("BusinessRuleTemplate")]
        public Guid BrtId { get; set; }
        [ForeignKey("BusinessRuleTemplatePropType")]
        public Guid BrtptId { get; set; }

        public BusinessRuleTemplatePropType BusinessRuleTemplatePropType { get; set; }
        public BusinessRuleTemplate BusinessRuleTemplate { get; set; }
    }
}
