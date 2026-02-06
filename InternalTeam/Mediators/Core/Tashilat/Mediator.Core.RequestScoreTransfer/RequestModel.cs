using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.RequestScoreTransfer
{
    public class RequestModel
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string SourceDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string DestinationDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter),"Range(0::)")]
        public decimal EqualityFactor { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::)")]
        public decimal BonusRate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::)")]
        public decimal TransferAmount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string SwiftCode { get; set; }

        public int? BranchCode { get; set; }

        public string EsCode { get; set; }

        public string LoanTypeCode { get; set; }

        public string RequesterType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Description { get; set; }

        public string PaymentType { get; set; }

        public bool? TransForLoan { get; set; }

        public int? TransferDuration { get; set; }
    }
}