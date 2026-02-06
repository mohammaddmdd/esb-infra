using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models.OutputRequestModels
{
    public class OutputConditionsTest
    {
        [JsonProperty("actionStatement", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ActionStatement { get; set; }

        [JsonProperty("active", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Active { get; set; }

        [JsonProperty("conditionId", NullValueHandling = NullValueHandling.Ignore)]
        public long ConditionId { get; set; }

        [JsonProperty("conditionStatement", NullValueHandling = NullValueHandling.Ignore)]
        public List<object> ConditionStatement { get; set; }

        [JsonProperty("timeRestriction", NullValueHandling = NullValueHandling.Ignore)]
        public OutputTimeRestrictionTest TimeRestriction { get; set; }

    }
}
