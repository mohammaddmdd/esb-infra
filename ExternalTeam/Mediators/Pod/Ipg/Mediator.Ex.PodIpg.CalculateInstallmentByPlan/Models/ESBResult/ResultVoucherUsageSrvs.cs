using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.ESBResult
{
    public class ResultVoucherUsageSrv
    {
        public string Hash { get; set; }
        [JsonConverter(typeof(LongToDateConverter))]
        public long? ConsumDate { get; set; }
        public decimal? UsedAmount { get; set; }
        public decimal? ConsumedAmount { get; set; }
        public bool? Canceled { get; set; }
        public ResultDestUser UserSrv { get; set; }
        public ResultVoucherShorterSrv VoucherShorterSrv { get; set; }
    }
}
