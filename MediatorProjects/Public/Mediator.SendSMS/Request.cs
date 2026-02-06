using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.SendSMS
{
    public class Request
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string MobileNumber { get; set; }

        public string TextMessage { get; set; }

    }

    public class SmsMessage
    {
        public string TextMessage { get; set; }
        public string MobileNumber { get; set; }
    }

}
