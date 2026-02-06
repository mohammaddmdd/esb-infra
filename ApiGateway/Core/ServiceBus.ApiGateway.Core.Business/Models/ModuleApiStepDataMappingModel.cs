using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record ModuleApiStepDataMappingModel
    {
        public Guid Id { get; set; }
        public string MappingArea { get; set; }
        public string ContentType { get; set; }
        public Dictionary<string, string> Headers { get; set; } = new Dictionary<string, string>();
        public string Content { get; set; }
        public Dictionary<string, string> ContentArray { get; set; }
        public HttpStatusCode? HttpStatusCode { get; set; }
        public bool MergeContent { get; set; }

        public static ModuleApiStepDataMappingModel Set(ModuleApiStepDataMapping model)
        {
            if (model == null) return null;

            return new ModuleApiStepDataMappingModel
            {
                Id = model.Id,
                MappingArea = model.MappingArea,
                ContentType = model.ContentType,
                Headers = model.Headers?.JsonDeserializeUnsafe<Dictionary<string, string>>() ?? new Dictionary<string, string>(),
                Content = model.Content,
                ContentArray =  model.ContentArray?.JsonDeserializeUnsafe<Dictionary<string, string>>() ?? new Dictionary<string, string>(),
                HttpStatusCode = model.HttpStatusCode,
                MergeContent = model.MergeContent
            };
        }
    }
}
