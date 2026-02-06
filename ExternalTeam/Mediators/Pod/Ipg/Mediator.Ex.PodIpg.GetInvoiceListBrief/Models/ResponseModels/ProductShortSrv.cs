using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class ProductShortSrv
    {
        public long? Id { get; set; }

        public string Name { get; set; }

        public string Description { get; set; }

        public decimal? Price { get; set; }

        public List<AttributeValueSrv> AttributeValues { get; set; }

        public string TemplateCode { get; set; }

        public CurrencySrv Currency { get; set; }

        public BusinessSoftSrv Business { get; set; }
    }
}
