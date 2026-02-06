using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.InputRequestModels
{
    public class InputCondition
    {
        public List<object> ActionStatement { get; set; }

        public bool? Active { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long ConditionId { get; set; }

        public List<object> ConditionStatement { get; set; }

        public InputTimeRestriction TimeRestriction { get; set; }
    }
}
