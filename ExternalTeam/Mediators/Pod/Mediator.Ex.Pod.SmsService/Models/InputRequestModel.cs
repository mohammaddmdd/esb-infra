
using System.Text.RegularExpressions;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Pod.SmsService.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MessageBody { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> MobileNumbers { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SmsType { get; set; }

        public string Scheduler { get; set; }

        public bool IsBadRequest()
        {
            return MobileNumbers == null || !MobileNumbers.Any() || MobileNumbers.Any(a => !new Regex(@"09[0-9]{9}").IsMatch(a)) || string.IsNullOrEmpty(MessageBody);
        }
    }

}
