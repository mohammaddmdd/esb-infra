using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResponseModels
{
    public class EventProfileConditionResonse
    {
        [JsonProperty("actionStatement")]
        public List<object> ActionStatement { get; set; }

        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("conditionId")]
        public long? ConditionId { get; set; }

        [JsonProperty("conditionStatement")]
        public List<object> ConditionStatement { get; set; }

        [JsonProperty("customized")]
        public bool? Customized { get; set; }

        [JsonProperty("priority")]
        public long? Priority { get; set; }

        [JsonProperty("timeRestriction")]
        public TimeRestrictionResponse TimeRestriction { get; set; }

        [JsonProperty("originId")]
        public long? OriginId { get; set; }

        [JsonProperty("original")]
        public bool? Original { get; set; }
    }
}
