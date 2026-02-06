using Mediator.DGT.PodNotinou.NotificationAddProfile.Models.InputModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.DGT.PodNotinou.NotificationAddProfile.Models
{
    public class InputRequest
    {
        //public List<InputEvent> Events { get; set; }
        //public List<InputExtraInfo> ExtraInfo { get; set; }
        public bool? Owner { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        public string Email { get; set; }

        public string Mobile { get; set; }

        public long? SsoId { get; set; }
    }
}


