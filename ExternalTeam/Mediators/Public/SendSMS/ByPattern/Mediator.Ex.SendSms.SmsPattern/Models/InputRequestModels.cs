using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Mediator.Ex.SendSms.SmsPattern.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string MessageBody { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> MobileNumbers { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string SmsType { get; set; }

        public string TransactionNumber { get; set; }
        public void Validate()
        {
            if (MobileNumbers == null || !MobileNumbers.Any() || MobileNumbers.Any(a => !new Regex(@"09[0-9]{9}").IsMatch(a)))
                throw new MediatorException("Check Input", 1038);
        }

    }
}
