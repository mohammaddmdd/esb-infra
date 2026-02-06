using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetActionsOfProfileEvent.Models.ResponseModels
{
    internal class ResponseAction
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
        public ResponseTemplate Template { get; set; }
    }
}
