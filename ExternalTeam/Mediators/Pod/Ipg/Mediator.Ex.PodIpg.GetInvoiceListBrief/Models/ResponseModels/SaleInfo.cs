using Mediator.Ex.PodIpg.GetInvoiceListBrief.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class SaleInfo
    {
        public long? Id { get; set; }

        public decimal? DiscountPercent { get; set; }
        //public double? DiscountPercent { get; set; }

        [JsonConverter(typeof(LongToDateConverter))]
        public long? StartDate { get; set; }


        [JsonConverter(typeof(LongToDateConverter))]
        public long? EndDate { get; set; }

        public string Type { get; set; }
    }
}
