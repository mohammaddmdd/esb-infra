using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Wallet.ChargeComplete.Models.SubModels
{
    public class ResponseOutputTest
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
