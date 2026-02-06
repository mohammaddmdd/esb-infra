using ServiceBus.ApiGateway.Core.Business.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record ModuleApiStepPropMappingModel
    {
        public Guid Id { get; set; }
        public string ValuePlace { get; set; }
        public string PropName { get; set; }
        public List<string> PropValuePaths { get; set; }
        public string ContentType { get; set; }
        public static ModuleApiStepPropMappingModel Set(ModuleApiStepPropMapping model)
        {
            if (model == null) return null;

            return new ModuleApiStepPropMappingModel
            {
                ContentType = model.ContentType,
                PropName = model.PropName,
                Id = model.Id,
                PropValuePaths = string.IsNullOrWhiteSpace(model.PropValuePaths) ? 
                new List<string>() : model.PropValuePaths.Split(',').ToList(),
                ValuePlace = model.ValuePlace,
            };
        }
    }
}
