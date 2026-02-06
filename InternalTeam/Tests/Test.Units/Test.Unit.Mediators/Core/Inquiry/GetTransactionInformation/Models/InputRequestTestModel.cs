using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.Inquiry.GetTransactionInformation.Models
{
    public class InputRequestTest
    {
        public string TransactionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD)")]
        public string FromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD)")]
        public string ToDate { get; set; }

        public string AsyncTrackerId { get; set; }
    }
}
