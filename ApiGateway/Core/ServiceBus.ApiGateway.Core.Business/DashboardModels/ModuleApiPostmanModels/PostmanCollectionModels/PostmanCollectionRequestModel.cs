using Newtonsoft.Json;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels.PostmanCollectionModels
{
    public class PostmanCollectionRequestModel
    {
        [JsonProperty("method")]
        public string Method { get; set; }

        [JsonProperty("header")]
        public List<PostmanCollectionHeaderModel> Header { get; set; }

        [JsonProperty("body")]
        public PostmanCollectionBodyModel Body { get; set; }

        [JsonProperty("url")]
        public PostmanCollectionUrlModel Url { get; set; }
    }
}