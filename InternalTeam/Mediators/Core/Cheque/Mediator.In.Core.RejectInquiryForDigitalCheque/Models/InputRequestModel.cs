using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.In.Core.RejectInquiryForDigitalCheque.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RequestCode { get; set; }
    }
}
