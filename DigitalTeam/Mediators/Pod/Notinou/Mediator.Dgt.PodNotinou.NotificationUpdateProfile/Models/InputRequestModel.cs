using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationUpdateProfile.Models.InputRequestModels
{
    public class InputRequest
    {
        public List<InputCondition> Conditions { get; set; }

        public long? EventId { get; set; }

        public bool? Owner { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        public string SecondaryId { get; set; }

        public string SecondaryIdType { get; set; }

        public string  Email { get; set; }

        public List<string> Mobile { get; set; }
    }
}
