using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResultModels
{
    public class ResultSubProductSrv
    {        
        public long? Id { get; set; }
        
        public ResultImageInfoSrv PreviewInfo { get; set; }
        
        public decimal? AvailableCount { get; set; }
        
        public decimal? Price { get; set; }
        
        public decimal? Discount { get; set; }
        
        public List<ResultAttributeValueSrv> AttributeValues { get; set; }
    }
}
