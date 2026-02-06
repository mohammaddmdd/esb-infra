using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record ModuleApiPropModel
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string DefaultValue { get; set; }

        public static ModuleApiPropModel Set(ModuleApiProp model)
        {
            if (model == null) return null;

            return new ModuleApiPropModel
            {
                Description = model.Description,
                Id = model.Id,
                Name = model.Name,
                DefaultValue = model.DefaultValue,
            };
        }
    }

}
