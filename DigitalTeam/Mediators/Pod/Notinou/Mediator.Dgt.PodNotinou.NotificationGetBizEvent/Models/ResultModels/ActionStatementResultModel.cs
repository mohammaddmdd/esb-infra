using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResultModels
{
    public class ActionStatementResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Action { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Type { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Name { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PType { get; set; }
    }
}
