using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseTransferToFollowerSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("amount")]
        public decimal? Amount { get; set; }
        [JsonProperty("date")]
        public string Date { get; set; }
        [JsonProperty("currency")]
        public ResponseCurrency Currency { get; set; }
        [JsonProperty("wallet")]
        public string Wallet { get; set; }
        [JsonProperty("description")]
        public string Description { get; set; }
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }
        [JsonProperty("walletSrv")]
        public ResponseWalletSrv WalletSrv { get; set; }
        [JsonProperty("causeType")]
        public string CauseType { get; set; }
        [JsonProperty("causeId")]
        public string CauseId { get; set; }
        [JsonProperty("creationDate")]
        public  long? CreationDate { get; set; }
        [JsonProperty("destUser")]
        public ResponseDestUser DestUser { get; set; }
    }
}
