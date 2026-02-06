using Newtonsoft.Json;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels.ModuleApiPostmanModels.PostmanCollectionModels
{
    public class PostmanCollectionModel
    {
        [JsonProperty("info")]
        public PostmanCollectionInfoModel Info { get; set; }

        [JsonProperty("item")]
        public List<PostmanCollectionItemModel> Item { get; set; }
    }
}