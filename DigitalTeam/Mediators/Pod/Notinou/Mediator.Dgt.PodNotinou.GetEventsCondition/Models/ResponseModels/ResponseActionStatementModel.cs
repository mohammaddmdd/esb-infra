using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResponseModels
{
    public class ResponseActionStatement
    {
        [JsonProperty("action")]
        public string Action { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("pType")]
        public string PType { get; set; }
    }
}
