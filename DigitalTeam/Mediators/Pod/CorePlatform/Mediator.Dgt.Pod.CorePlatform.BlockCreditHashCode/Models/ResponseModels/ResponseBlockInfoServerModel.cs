using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCreditHashCode.Models.ResponseModels
{
    public class ResponseBlockInfoServer
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("issuer")]
        public ResponseUserServer Issuer { get; set; }

        [JsonProperty("srcWallet")]
        public string SourceWallet { get; set; }

        [JsonProperty("srcGuild")]
        public ResponseGuildCode SourceGuild { get; set; }

        [JsonProperty("unblockAmount")]
        public decimal? UnblockAmount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("blockedUser")]
        public ResponseUserServer BlockedUser { get; set; }

        [JsonProperty("letterInfo")]
        public ResponseLetterServer LetterInfo { get; set; }

        [JsonProperty("willBeBlockAmount")]
        public decimal? WillBeBlockAmount { get; set; }

        [JsonProperty("wallet")]
        public ResponseWallet Wallet { get; set; }

        [JsonProperty("blockEndDate")]
        public long? BlockEndDate { get; set; }

        [JsonProperty("causeType")]
        public string CauseType { get; set; }

        [JsonProperty("paymentNumber")]
        public string PaymentNumber { get; set; }

        [JsonProperty("paymentToolType")]
        public string PaymentToolType { get; set; }

        [JsonProperty("paymentLink")]
        public string PaymentLink { get; set; }

        [JsonProperty("sendSmsForConfirm")]
        public bool? SendSmsForConfirm { get; set; }

        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

        [JsonProperty("unblockInfoSrvList")]
        public List<ResponseUnblockInfoServer> UnblockInfos { get; set; }

        [JsonProperty("metadata")]
        public ResponseBlockInfoMetadataServer Metadata { get; set; }


    }
}
