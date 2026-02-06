using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResultModels
{
    public class ConditionStatementResult
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Field { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Opp { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Val { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string POpp { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PField { get; set; }
    }
}
