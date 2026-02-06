using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Pod.InquiryDepositScore
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string FromDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string ToDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ConsideredBlockAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        public decimal MinAmount { get; set; }

        public string DepositNumber { get; set; }

    }
}