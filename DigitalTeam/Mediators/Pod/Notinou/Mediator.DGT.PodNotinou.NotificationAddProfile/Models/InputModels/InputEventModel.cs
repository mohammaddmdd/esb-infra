using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels
{
    public class InputEvent
    {
        [JsonProperty(Required = Required.Always)]
        public long EventId { get; set; }

        public bool BusinessActivation { get; set; }

        public List<InputCondition> Conditions { get; set; }
    }
}
