using Newtonsoft.Json;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryActivityDepositBroker.Models.ResponseModels
{
    public class ResponseActivityDepositBroker
    {
        [JsonProperty("uniqueNumber")]
        public long? UniqueNumber { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("iban")]
        public string Iban { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("brokerPermission")]
        public long? BrokerPermission { get; set; }

        [JsonProperty("actionNumber")]
        public string ActionNumber { get; set; }

        [JsonProperty("action")]
        public long? Action { get; set; }

        [JsonProperty("transactionId")]
        public string TransactionId { get; set; }

        [JsonProperty("actionTime")]
        public string ActionTime { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
