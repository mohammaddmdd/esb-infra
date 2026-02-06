using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.LoyalScoreHistory.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD)")]
        public string FromDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD)")]
        public string ToDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Page { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Size { get; set; }

    }
}
