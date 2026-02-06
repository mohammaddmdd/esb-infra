using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels
{
    public class ResponsePromissoryValue
    {
        [JsonProperty("uniqueNumber")]
        public long UniqueNumber { get; set; }

        [JsonProperty("recordVersion")]
        public long RecordVersion { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [JsonProperty("assuranceSerial")]
        public string AssuranceSerial { get; set; }

        [JsonProperty("guarantors")]
        public List<ResponsePromissoryValueGuarantor> Guarantors { get; set; }
    }
}
