using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.IssueLoanPrimaryAmountInvoice.Models.ResultModels
{
    public class ResultInvoiceItemSrv
    {        
        public long? Id { get; set; }
        
        public ResultProductSrv ProductSrv { get; set; }
        
        public ResultProductShortSrv ProductShortSrv { get; set; }
        
        public decimal? Amount { get; set; }
        
        public string Description { get; set; }
        
        public decimal? Quantity { get; set; }
        
        public decimal? Discount { get; set; }
        
        public List<ResultVoucherUsageSrv> VoucherUsageSrvs { get; set; }
    }
}
