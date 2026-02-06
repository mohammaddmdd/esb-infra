using System;


namespace ServiceBus.Dashboard.Api.SharedModel.Feature.AppSettings.Models
{
    public class StaticValueDTO
    {
        public Guid Guid { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public int? ClientId { get; set; }
        public int? ModuleId { get; set; }
        public int? ModuleApiId { get; set; }
        public int? SubscriptionId { get; set; }

    }
}