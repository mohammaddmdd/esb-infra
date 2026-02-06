using Newtonsoft.Json;
using ServiceBus.Dashboard.Core.Business.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Models
{
    public class SwaggerModels
    {
        [JsonProperty("openapi")]
        public string Openapi { get; set; }
        [JsonProperty("info")]
        public Info Info { get; set; }
        [JsonProperty("externalDocs")]
        public ExternalDocs ExternalDocs { get; set; }
        [JsonProperty("paths")]
        public Dictionary<string, object> Paths { get; set; }
        [JsonProperty("components")]
        public Components Components { get; set; }
    }

    public class Info
    {
        [JsonProperty("title")]
        public string Title { get; set; }
        [JsonProperty("version")]
        public string Version { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }

        public static Info Set(SwaggerOption swaggerOption)
        {
            return new Info
            {
                Title = swaggerOption.InfoTitle,
                Version = swaggerOption.InfoVersion,
                Description = swaggerOption.InfoDescription
            };
        }
    }

    public class ExternalDocs
    {
        [JsonProperty("url")]
        public string Url { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }

        public static ExternalDocs Set(SwaggerOption swaggerOption)
        {
            return new ExternalDocs
            {
                Description = swaggerOption.ExternalDocsDescription,
                Url = swaggerOption.ExternalDocsUrl,
            };
        }
    }
}
