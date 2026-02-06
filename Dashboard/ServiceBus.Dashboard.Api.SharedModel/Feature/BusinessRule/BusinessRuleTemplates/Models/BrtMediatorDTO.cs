
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Mediators.Models;

namespace ServiceBus.Dashboard.Feature.BusinessRule.BusinessRuleTemplates.Models
{
    public class BrtMediatorDTO
    {
        public Guid Id { get; set; }
        public Guid BrtId { get; set; }
        public Guid MediatorId { get; set; }
        public MediatorDTO Mediator { get; set; }
        public int Step { get; set; }

    }
}