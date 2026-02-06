using Newtonsoft.Json;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels.PostmanCollectionModels
{
    public class PostmanCollectionInfoModel
    {
        [JsonProperty("_postman_id")]
        public string PostmnanId { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("schema")]
        public string Schema { get; set; }
    }
}