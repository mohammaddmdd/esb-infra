using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models.ResponseModels
{
    public class ResponseBlockInfo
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
        public ResponseIssuer Issuer { get; set; }

        [JsonProperty("srcWallet")]
        public string SourceWallet { get; set; }

        [JsonProperty("unblockAmount")]
        public decimal? UnBlockAmount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("blockedUser")]
        public ResponseBlockedUser BlockedUser { get; set; }

        [JsonProperty("willBeBlockAmount")]
        public decimal? WillBeBlockAmount { get; set; }

        [JsonProperty("wallet")]
        public ResponseWallet Wallet { get; set; }

        [JsonProperty("blockEndDate")]
        public long? BlockEndDate { get; set; }

        [JsonProperty("causeType")]
        public string CauseType { get; set; }

        [JsonProperty("sendSmsForConfirm")]
        public bool? SendSmsForConfirm { get; set; }

        [JsonProperty("cancelDate")]
        public long? CancelDate { get; set; }

        [JsonProperty("unblockInfoSrvList")]
        public List<ResponseUnBlockInfo> UnBlockInfos { get; set; }
    }
}
