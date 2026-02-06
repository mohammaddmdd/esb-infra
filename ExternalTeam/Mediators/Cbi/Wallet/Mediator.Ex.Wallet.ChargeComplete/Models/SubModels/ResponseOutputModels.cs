using Newtonsoft.Json;
namespace Mediator.Ex.Wallet.ChargeComplete.Models.SubModels
{
    public class ResponseOutput
    {
        [JsonProperty("traceCode")]
        public long? TraceCode { get; set; }

        [JsonProperty("amount")]
        public int? Amount { get; set; }

        [JsonProperty("referenceNo")]
        public string ReferenceNo { get; set; }

        [JsonProperty("responseTime")]
        public string ResponseTime { get; set; }

        [JsonProperty("wageAmount")]
        public int? WageAmount { get; set; }
    }
}
