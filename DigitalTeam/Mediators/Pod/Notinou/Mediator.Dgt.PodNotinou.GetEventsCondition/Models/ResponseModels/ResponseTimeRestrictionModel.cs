using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResponseModels
{
    public class ResponseTimeRestriction
    {
        [JsonProperty("sendTime")]
        public string SendTime { get; set; }

        [JsonProperty("to")]
        public string To { get; set; }

        [JsonProperty("from")]
        public string From { get; set; }
    }
}
