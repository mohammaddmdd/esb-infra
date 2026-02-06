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
    public class BusinessRuleItem
    {

        public BusinessRuleItem()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        [ForeignKey("BusinessRule")]
        public Guid BusinessRuleId { get; set; }
        [ForeignKey("BusinessRuleTemplateProp")]
        public Guid? BrtPropId { get; set; }
        [ForeignKey("BusinessRuleTemplatePropOperator")]
        public Guid? BrtPropOperatorId { get; set; }
        public InputPlace InputPlace { get; set; }
        public string InputSelectorString { get; set; }
        public string SpecificError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public string ExpectedValue { get; set; }
        public string DeletePath { get; set; }
        public bool IsMandetory { get; set; }
        public bool IsActive { get; set; }
        public BusinessRule BusinessRule { get; set; }
        public BusinessRuleTemplateProp BusinessRuleTemplateProp { get; set; }
        public BusinessRuleTemplatePropOperator BusinessRuleTemplatePropOperator { get; set; }

    }
}
