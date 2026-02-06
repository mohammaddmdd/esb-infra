using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class BusinessRuleTemplateMediator 
    {
        public BusinessRuleTemplateMediator()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        [ForeignKey("BusinessRuleTemplate")]
        public Guid BrtId { get; set; }
        [ForeignKey("Mediator")]
        public Guid MediatorId { get; set; }
        public int Step { get; set; }
        public Mediator Mediator { get; set; }
        public BusinessRuleTemplate BusinessRuleTemplate { get; set; }
    }
}
