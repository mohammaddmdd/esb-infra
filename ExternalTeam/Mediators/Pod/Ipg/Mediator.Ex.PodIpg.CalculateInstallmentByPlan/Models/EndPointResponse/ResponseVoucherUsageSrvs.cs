using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class VoucherUsageSrv
    {
        [JsonProperty("hash")]
        public string Hash { get; set; }
        [JsonProperty("consumDate")]
        public long? ConsumDate { get; set; }
        [JsonProperty("usedAmount")]
        public decimal? UsedAmount { get; set; }
        [JsonProperty("consumedAmount")]
        public decimal? ConsumedAmount { get; set; }
        [JsonProperty("canceled")]
        public bool? Canceled { get; set; }
        [JsonProperty("userSrv")]
        public ResponseDestUser UserSrv { get; set; }
        [JsonProperty("voucherShorterSrv")]
        public ResponseVoucherShorterSrv VoucherShorterSrv { get; set; }
    }
}
