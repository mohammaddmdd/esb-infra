using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class StaticValue 
    {
        public StaticValue()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }

        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Value { get; set; }
        public string Description { get; set; }
        public int? ClientId { get; set; }
        public int? ModuleId { get; set; }
        public int? ModuleApiId { get; set; }
        public int? SubscriptionId { get; set; }
        public Client Client { get; set; }
        public Module Module { get; set; }
        public ModuleApi ModuleApi { get; set; }
        public Subscription Subscription { get; set; }

    }
}
