using Newtonsoft.Json;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels.PostmanCollectionModels
{
    public class PostmanCollectionBodyOptionsModel
    {
        [JsonProperty("raw")]
        public PostmanCollectionBodyOptionsRawModel Raw { get; set; }
    }
}