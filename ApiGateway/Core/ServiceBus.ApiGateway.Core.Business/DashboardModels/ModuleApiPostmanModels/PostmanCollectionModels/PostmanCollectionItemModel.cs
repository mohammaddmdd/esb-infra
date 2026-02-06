using Newtonsoft.Json;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels.PostmanCollectionModels
{
    public class PostmanCollectionItemModel
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("request")]
        public PostmanCollectionRequestModel Request { get; set; }
    }
}