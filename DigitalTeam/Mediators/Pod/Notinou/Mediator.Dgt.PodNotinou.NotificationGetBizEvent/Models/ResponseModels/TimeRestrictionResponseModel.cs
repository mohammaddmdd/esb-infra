using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResponseModels
{
    public class TimeRestrictionResponse
    {
        [JsonProperty("from")]
        public string From { get; set; }

        [JsonProperty("sendTime")]
        public string SendTime { get; set; }

        [JsonProperty("to")]
        public string To { get; set; }
    }
}
