using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class EventBusTopic
    {
        public EventBusTopic()
        {
            if (Id == Guid.Empty)
                Id = Guid.NewGuid();
        }
        [Key]
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public List<EventBusTopicModuleApi> EventBusTopicModuleApis { get; set; }
        public DateTime LastModifyDate { get; set; }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string ClientId { get; set; }
        public bool UseSchemaRegistry { get; set; }

    }
}
