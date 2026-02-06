using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.BillCharge.Purchase
{
    public interface IRequestBody { }

    public class PurchaseRequest : IRequestBody
    {
        public int ProductId = 1;

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string PaymentId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string BillId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string PAN { get; set; }

        public string TraceNo { get; set; }

        public string ReferenceNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string BranchIndex { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string RegionIndex { get; set; }

        public string RequestDate { get; set; }

        public string RequestTime { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string TerminalType { get; set; }

        public string ClientGuid { get; set; }

        public string TerminalId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Rial { get; set; }
    }
}