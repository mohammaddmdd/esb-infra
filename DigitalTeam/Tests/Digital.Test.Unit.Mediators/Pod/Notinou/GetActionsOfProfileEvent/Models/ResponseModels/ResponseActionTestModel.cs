using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models.ResponseModels
{
    public class ResponseActionTest
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("template")]
        public ResponseTemplateTest Template { get; set; }
    }
}
