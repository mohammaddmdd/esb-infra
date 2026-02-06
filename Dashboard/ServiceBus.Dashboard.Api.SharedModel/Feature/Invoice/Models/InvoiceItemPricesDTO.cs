using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Invoice.Models
{
    public class InvoiceItemPricesDTO
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int Price { get; set; }
        public int Count { get; set; }
    }
}
