using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.DetermineSatnaPodStatus.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        public string ReferenceNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FromDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ToDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FromTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ToTime { get; set; }
    }
}
