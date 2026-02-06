using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SmsNotifStatus.Inquiry.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(11:11)=>1114;Regex(09[0-9]{9})=>1194")]
        public string MobileNumber { get; set; }
    }
}
