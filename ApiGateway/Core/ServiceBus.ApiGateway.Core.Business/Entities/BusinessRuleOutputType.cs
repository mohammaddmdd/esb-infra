using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class BusinessRuleOutputType
    {
        public BusinessRuleOutputType()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        public string Items { get; set; }
        public bool IsBlackList { get; set; }
        [ForeignKey("BusinessRule")]
        public Guid BusinessRuleId { get; set; }
        public BusinessRule BusinessRule { get; set; }
    }
}
