using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels
{
    public class BlockInfoSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("currency")]
        public CurrencySrv Currency { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("issuer")]
        public UserSrv Issuer { get; set; }

        [JsonProperty("srcWallet")]
        public string SrcWallet { get; set; }

        [JsonProperty("srcGuild")]
        public GuildSrv SrcGuild { get; set; }

        [JsonProperty("unblockAmount")]
        public decimal? UnblockAmount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("unblockInfoSrvList")]
        public List<UnblockInfoSrv> UnblockInfoSrvList { get; set; }

        [JsonProperty("blockedUser")]
        public UserSrv BlockedUser { get; set; }

        [JsonProperty("letterInfo")]
        public LetterSrv LetterInfo { get; set; }

        [JsonProperty("willBeBlockAmount")]
        public decimal? WillBeBlockAmount { get; set; }

        [JsonProperty("wallet")]
        public WalletSrv Wallet { get; set; }

        [JsonProperty("blockEndDate")]
        public long? BlockEndDate { get; set; }

        [JsonProperty("causeType")]
        public string CauseType { get; set; }

        [JsonProperty("paymentNumber")]
        public string PaymentNumber { get; set; }

        [JsonProperty("paymentToolType")]
        public string PaymentToolType { get; set; }
    }
}
