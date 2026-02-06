using System;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class Header : Entity
    {
        public int Id { get; set; }
        public string OutgoingName { get; set; }
        public int? ModuleId { get; set; }
        public int? ModuleApiId { get; set; }
        public Guid? ModuleApiStepId { get; set; }
        public bool IsActive { get; set; }
        public Module Module { get; set; }
        public ModuleApi ModuleApi { get; set; }
        public ModuleApiStep ModuleApiStep { get; set; }
    }
}