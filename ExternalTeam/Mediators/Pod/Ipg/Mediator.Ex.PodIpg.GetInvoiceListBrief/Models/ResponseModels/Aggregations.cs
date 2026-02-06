using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class Aggregations
    {
        [JsonProperty("payableAmountSum")]
        public decimal? PayableAmountSum { get; set; }


        [JsonProperty("delegationAmountSum")]
        public decimal? DelegationAmountSum { get; set; }


        [JsonProperty("totalAmountSum")]
        public decimal? TotalAmountSum { get; set; }
    }
}
