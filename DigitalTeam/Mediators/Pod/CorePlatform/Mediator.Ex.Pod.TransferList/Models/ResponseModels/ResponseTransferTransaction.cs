using Newtonsoft.Json;

namespace Mediator.Ex.Pod.TransferList.Models.ResponseModels
{
    public class ResponseTransferTransaction
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("customerProfileSrv")]
        public ResponseCustomerProfileSrv CustomerProfile { get; set; }

        [JsonProperty("requestDate")]
        public long? RequestDate { get; set; }

        [JsonProperty("transferDate")]
        public long? TransferDate { get; set; }

        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("toolId")]
        public string ToolId { get; set; }

        [JsonProperty("toolCode")]
        public string ToolCode { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("walletSrv")]
        public ResponseWalletSrv Wallet { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonProperty("destUserSrv")]
        public ResponseDestUserSrv DestUser { get; set; }
    }
}
