using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryBlockedDepositBroker.Models.ResponseModels
{
    public class ResponseBlockedDepositBroker
    {
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("actionNumber")]
        public string ActionNumber { get; set; }

        [JsonProperty("totalBlockAmount")]
        public decimal? TotalBlockAmount { get; set; }

        [JsonProperty("totalUnblockAmount")]
        public decimal? TotalUnblockAmount { get; set; }

        [JsonProperty("remainBlockAmount")]
        public decimal? RemainBlockAmount { get; set; }
    }
}
