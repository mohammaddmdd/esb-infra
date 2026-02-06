using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResponseModels
{
    public class ResponseVoucherUsageSrv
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
        public ResponseUserSrv User { get; set; }

        [JsonProperty("voucherShorterSrv")]
        public ResponseVoucherShorterSrv VoucherShorter { get; set; }
    }
}
