using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResultModels
{
    public class ResultVoucherUsageSrv
    {        
        public string Hash { get; set; }

        [JsonConverter(typeof(LongToDateConverter))]
        public long? ConsumDate { get; set; }
        
        public decimal? UsedAmount { get; set; }
        
        public decimal? ConsumedAmount { get; set; }
        
        public bool? Canceled { get; set; }
        
        public ResultUserSrv UserSrv { get; set; }
        
        public ResultVoucherShorterSrv VoucherShorterSrv { get; set; }
    }
}
