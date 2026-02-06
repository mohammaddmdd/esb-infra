using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.SearchDetails.Models.ResponseModels
{
    public class ResponsePromissoryValueGuarantor
    {
        [JsonProperty("uniqueNumber")]
        public long UniqueNumber { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("status")]
        public int Status { get; set; }
    }
}
