using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Invoice.Models
{
    public class InvoiceItemDTO
    {
        public InvoiceItemDTO()
        {
            Prices = new List<InvoiceItemPricesDTO>();
        }

        public int SubscriptionApiId { get; set; }
        public string ApiName { get; set; }
        public int ModuleApiId { get; set; }
        public int ModuleId { get; set; }
        public string ModuleName { get; set; }
        public List<InvoiceItemPricesDTO> Prices { get; set; }
    }
}