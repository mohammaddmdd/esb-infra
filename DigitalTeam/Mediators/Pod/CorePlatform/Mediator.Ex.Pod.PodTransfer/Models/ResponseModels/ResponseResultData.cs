using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResponseModels
{
    public class ResponseResultData
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("requestDate")]
        public long? RequestDate { get; set; }

        [JsonProperty("customerProfileSrv")]
        public ResponseCustomerProfileSrv CustomerProfileSrv { get; set; }

        [JsonProperty("transferDate")]
        public long? TransferDate { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonProperty("toolCode")]
        public string ToolCode { get; set; }

        [JsonProperty("toolId")]
        public string ToolId { get; set; }

        [JsonProperty("destUserSrv")]
        public ResponseDestUserSrv DestUserSrv { get; set; }

        [JsonProperty("walletSrv")]
        public ReponseWalletsrv WalletSrv { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

        [JsonProperty("detailType")]
        public ResponseDetailType DetailType { get; set; }

        [JsonProperty("issuer")]
        public ResponseIssuer Issuer  { get; set; }

        [JsonProperty("customerAccount")]
        public ResponseCustomerAccount CustomerAccount { get; set; }

        [JsonProperty("polTransfer")]
        public ResponsePolTransfer PolTransfer { get; set; }

        [JsonProperty("srcToolId")]
        public string SrcToolId { get; set; }

        [JsonProperty("srcToolCode")]
        public string SrcToolCode { get; set; }

        [JsonProperty("paymentId")]
        public string PaymentId { get; set; }

    }
}
