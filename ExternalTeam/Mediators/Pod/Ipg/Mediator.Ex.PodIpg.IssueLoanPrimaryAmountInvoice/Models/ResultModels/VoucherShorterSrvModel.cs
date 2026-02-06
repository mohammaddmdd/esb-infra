using Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Helpers;
using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResultModels
{
    public class ResultVoucherShorterSrv
    {        
        public long? Id { get; set; }
        
        public bool? Active { get; set; }
        
        public string Name { get; set; }
        
        public string Hash { get; set; }
        
        public string Description { get; set; }
        
        public decimal? CreditAmount { get; set; }
        
        //public float? DiscountPercentage { get; set; }
        public decimal? DiscountPercentage { get; set; }

        [JsonConverter(typeof(LongToDateConverter))]
        public long? CreationDate { get; set; }

        [JsonConverter(typeof(LongToDateConverter))]
        public long? ExpireDate { get; set; }
        
        public decimal? UsedAmount { get; set; }
        
        public long? Type { get; set; }
        
        public long? PerUserUsageLimitCount { get; set; }
        
        public bool? Used { get; set; }
    }
}
