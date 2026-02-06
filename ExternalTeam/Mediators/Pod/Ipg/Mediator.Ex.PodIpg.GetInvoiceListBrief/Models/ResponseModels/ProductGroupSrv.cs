using System.Collections.Generic;

namespace Mediator.Ex.PodIpg.GetInvoiceListBrief.Models.ResponseModels
{
    public class ProductGroupSrv
    {
        public long? Id { get; set; }

        public List<string> SharedAttributeCodes { get; set; }
    }
}
