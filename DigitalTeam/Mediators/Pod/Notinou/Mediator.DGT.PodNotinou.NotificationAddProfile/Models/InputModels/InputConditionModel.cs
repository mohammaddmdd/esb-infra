using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels
{
    public class InputCondition
    {
        public List<object> ActionStatements { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long ConditionId { get; set; }

        public bool Active { get; set; }

        public List<object> ConditionStatement { get; set; }

        public TimeRestriction TimeRestriction { get; set; }
    }
}
