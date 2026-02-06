using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CreateMultiDigitalAccount.Models.ResponseModels
{
    public class ResponseTransferToUser
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("amount")]
        public decimal? Amount { get; set; }

        [JsonProperty("date")]
        public long? Date { get; set; }

        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }

        [JsonProperty("wallet")]
        public string Wallet { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }

        [JsonProperty("walletSrv")]
        public ResponseWallet WalletSrv { get; set; }

        [JsonProperty("causeType")]
        public string CauseType { get; set; }

        [JsonProperty("causeId")]
        public string CauseId { get; set; }

        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }

        [JsonProperty("destUser")]
        public ResponseUser DestUser { get; set; }

        [JsonProperty("srcUser")]
        public ResponseUser SrcUser { get; set; }

        [JsonProperty("caller")]
        public ResponseUser Caller { get; set; }
        
        [JsonProperty("destGuild")]
        public ResponseCategoryElement DestGuild { get; set; }

    }
}