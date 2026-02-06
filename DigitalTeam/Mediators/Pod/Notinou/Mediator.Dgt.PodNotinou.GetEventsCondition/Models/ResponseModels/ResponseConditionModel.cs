using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.GetEventsCondition.Models.ResponseModels
{
    public class ResponseCondition
    {
        [JsonProperty("conditionId")]
        public long? ConditionId { get; set; }

        [JsonProperty("originId")]
        public long? OriginId { get; set; }

        [JsonProperty("conditionStatement")]
        public List<object> ConditionStatement { get; set; }

        [JsonProperty("actionStatement")]
        public List<object> ActionStatement { get; set; }

        [JsonProperty("timeRestriction")]
        public ResponseTimeRestriction TimeRestriction { get; set; }

        [JsonProperty("priority")]
        public long? Priority { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("customized")]
        public bool? Customized { get; set; }

        [JsonProperty("conditionType")]
        public string ConditionType { get; set; }
    }
}
