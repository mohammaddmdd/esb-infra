using Newtonsoft.Json;

namespace Mediator.In.ModernBanking.TransferMoney.Models
{
    public class SuccessResponseModel
    {
        [JsonProperty("id")]
        public string Id { get; set; }

        [JsonProperty("sourceDepositNumber")]
        public string SourceDepositNumber { get; set; }

        [JsonProperty("destinationDepositNumber")]
        public string DestDepositNumber { get; set; }

        [JsonProperty("destinationDepositOwnerName")]
        public string DestDepositOwner { get; set; }

        [JsonProperty("transactionDate")]
        public string TransactionDate { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("uiReferenceNumber")]
        public string UiReferenceNumber { get; set; }
    }
}
