using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.SSO.SentCustomerVerificationOtp.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerNumber { get; set; }

        public string UserName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Action { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string AccountType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string LoginMethodSubType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string MobileNumber { get; set; }



    }
}