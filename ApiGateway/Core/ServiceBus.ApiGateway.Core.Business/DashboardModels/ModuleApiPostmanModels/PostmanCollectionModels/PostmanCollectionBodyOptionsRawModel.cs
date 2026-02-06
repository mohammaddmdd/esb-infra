using Newtonsoft.Json;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels.PostmanCollectionModels
{
    public class PostmanCollectionBodyOptionsRawModel
    {
        [JsonProperty("language")]
        public string Language { get; set; }
    }
}