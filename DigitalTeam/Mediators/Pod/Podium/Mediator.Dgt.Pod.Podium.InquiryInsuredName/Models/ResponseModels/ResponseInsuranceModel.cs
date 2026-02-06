using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models.ResponseModels
{
    internal class ResponseInsurance
    {
        [JsonProperty("PolicyNumber")]
        public string PolicyNumber { get; set; }

        [JsonProperty("InsuredNameFamily")]
        public string InsuredNameFamily { get; set; }

        [JsonProperty("HolderNameFamily")]
        public string HolderNameFamily { get; set; }

        [JsonProperty("DueDateGhest")]
        public string DueDateGhest { get; set; }

        [JsonProperty("GhestNo")]
        public long? GhestNo { get; set; }

        [JsonProperty("AmountGhest")]
        public decimal? AmountGhest { get; set; }

        [JsonProperty("StatusCode")]
        public string StatusCode { get; set; }

        [JsonProperty("StatusMessage")]
        public string StatusMessage { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }
    }
}
