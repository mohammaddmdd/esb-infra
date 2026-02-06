using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class EventBusTopicModuleApi
    {
        public EventBusTopicModuleApi()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }
        [Key]
        public Guid Id { get; set; }
        public int ModuleApiId { get; set; }
        public Guid EventBusTopicId { get; set; }
        public bool IsActive { get; set; }
        public AcknowledgementStrategy AcknowledgementStrategy { get; set; }
        public ProcessStrategy ProcessStrategy { get; set; }
        public int MaxConcurrentRequest { get; set; }
        public bool IsBatch { get; set; }
        public int MaxBatchTime { get; set; }
        public int MaxBatchCount { get; set; }
        public virtual ModuleApi ModuleApi { get; set; }
        public virtual EventBusTopic EventBusTopic { get; set; }
        public virtual Mediator WrapperMediator { get; set; }
        public string GroupId { get; set; }

    }
}