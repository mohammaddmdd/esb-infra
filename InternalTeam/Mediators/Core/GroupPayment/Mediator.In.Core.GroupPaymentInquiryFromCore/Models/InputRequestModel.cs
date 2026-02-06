using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GroupPaymentInquiryFromCore.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }
        public long? LineNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FirstIndex { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string LastIndex { get; set; }
    }
}
