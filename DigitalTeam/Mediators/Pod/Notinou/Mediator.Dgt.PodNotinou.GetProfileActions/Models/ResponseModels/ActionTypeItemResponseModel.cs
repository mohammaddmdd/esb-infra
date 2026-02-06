using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetProfileActions.Models.ResponseModels
{
    public class ActionTypeItemResponse
    {
        [JsonProperty("actionType")]
        public string ActionType { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("persianType")]
        public string PersianType { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }
    }
}
