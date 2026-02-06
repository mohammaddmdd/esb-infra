using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models
{
    public class ModuleHeaderDTO
    {
        public List<StaticHeaderDTO> Static { get; set; } = new();
        public List<TransformHeaderDTO> Transform { get; set; } = new();
        public List<SystemHeaderDTO> System { get; set; } = new();
    }

    public class StaticHeaderDTO
    {
        public int Id { get; set; }
        public string OutgoingName { get; set; }
        public string Value { get; set; }
        public bool IsActive { get; set; }
        public int? ModuleId { get; set; }
        public int? ModuleApiId { get; set; }
        public Guid? ModuleApiStepId { get; set; }
    }

    public class TransformHeaderDTO
    {
        public int Id { get; set; }
        public string OutgoingName { get; set; }
        public string IncomingName { get; set; }
        public HeaderType HeaderType { get; set; }
        public bool IsActive { get; set; }
        public int? ModuleId { get; set; }
        public int? ModuleApiId { get; set; }
        public Guid? ModuleApiStepId { get; set; }
    }

    public class SystemHeaderDTO
    {
        public int Id { get; set; }
        public string OutgoingName { get; set; }
        public SystemHeaderType SystemHeaderType { get; set; }
        public bool IsActive { get; set; }
        public int? ModuleId { get; set; }
        public int? ModuleApiId { get; set; }
        public Guid? ModuleApiStepId { get; set; }
    }
}
