using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Ex.SmsNotifStatus.Upsert.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(11:11)=>1114;Regex(09[0-9]{9})=>1194")]
        public string MobileNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsActiveSms { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsActiveNotif { get; set; }

        public void Validate()
        {
            if (!IsActiveNotif && !IsActiveSms)
                throw new MediatorException("InvalidInputRequest", 1038, new List<ErrorItemWithValue>()
                {
                    new ErrorItemWithValue(){ Code = 4155, ParamName = nameof(IsActiveSms), ParamPath = nameof(IsActiveSms)},
                    new ErrorItemWithValue(){ Code = 4155, ParamName = nameof(IsActiveNotif), ParamPath = nameof(IsActiveNotif)}
                });
        }
    }
}
