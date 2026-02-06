using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels
{
    public class InputExtraInfo
    {
        public List<InputEvent> Events { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SecondaryId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SecondaryIdType { get; set; }

        public List<string> Mobile { get; set; }

        public string Email { get; set; }
    }
}
