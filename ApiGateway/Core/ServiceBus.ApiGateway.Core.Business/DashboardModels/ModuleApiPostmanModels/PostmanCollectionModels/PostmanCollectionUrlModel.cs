using Newtonsoft.Json;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels.PostmanCollectionModels
{
    public class PostmanCollectionUrlModel
    {
        [JsonProperty("raw")]
        public string Raw { get; set; }

        [JsonProperty("protocol")]
        public string Protocol { get; set; }

        [JsonProperty("host")]
        public List<string> Host { get; set; }

        [JsonProperty("port")]
        public string Port { get; set; }

        [JsonProperty("path")]
        public List<string> Path { get; set; }
    }
}