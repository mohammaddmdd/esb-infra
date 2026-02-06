using Mediator.Ex.PodIpg.GetInvoiceListBrief.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class VoucherUsageSrv
    {
        public string Hash { get; set; }


        [JsonConverter(typeof(LongToDateConverter))]
        public long? ConsumDate { get; set; }

        public decimal? UsedAmount { get; set; }

        public decimal? ConsumedAmount { get; set; }

        public bool? Canceled { get; set; }

        public UserSrv UserSrv { get; set; }

        public VoucherShorterSrv VoucherShorterSrv { get; set; }
    }
}
