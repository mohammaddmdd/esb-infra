using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.CorePlatform.BlockAccount.Models.ResponseModels
{
    public class ResponseResultTest
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrencyTest Currency { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("issuer")]
        public ResponseIssuerTest Issuer { get; set; }

        [JsonProperty("srcWallet")]
        public string SrcWallet { get; set; }

        [JsonProperty("unblockAmount")]
        public decimal? UnblockAmount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("blockedUser")]
        public ResponseBlockedUserTest BlockedUser { get; set; }

        [JsonProperty("letterInfo")]
        public ResponseLetterInfoTest LetterInfo { get; set; }

        [JsonProperty("willBeBlockAmount")]
        public decimal? WillBeBlockAmount { get; set; }

        [JsonProperty("wallet")]
        public ResponseWalletTest Wallet { get; set; }

        [JsonProperty("blockEndDate")]
        public long? BlockEndDate { get; set; }

        [JsonProperty("causeType")]
        public string CauseType { get; set; }

        [JsonProperty("branchCode")]
        public decimal? BranchCode { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }
    }
}