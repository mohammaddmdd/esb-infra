using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class InvoiceItemSrv
    {
        public long? Id { get; set; }

        public ProductSrv ProductSrv { get; set; }

        public ProductShortSrv ProductShortSrv { get; set; }

        public decimal? Amount { get; set; }

        public string Description { get; set; }

        public decimal? Quantity { get; set; }

        public decimal? Discount { get; set; }

        public List<VoucherUsageSrv> VoucherUsageSrvs { get; set; }
    }
}
