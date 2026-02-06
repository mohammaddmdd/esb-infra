using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResultModels
{
    public class ResultSaleInfo
    {        
        public long? Id { get; set; }
                
        public decimal? DiscountPercent { get; set; }

        [JsonConverter(typeof(LongToDateConverter))]
        public long? StartDate { get; set; }

        [JsonConverter(typeof(LongToDateConverter))]
        public long? EndDate { get; set; }
        
        public string Type { get; set; }
    }
}
