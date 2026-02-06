using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Invoice.Models
{
    public class InvoiceDTO
    {
        public int Id { get; set; }
        public int ClientId { get; set; }
        public int CustomerId { get; set; }
        public string ClientName { get; set; }
        public string CustomerName { get; set; }
        public int AgreedCost { get; set; }
        public int Discount { get; set; }

        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public InvoiceState InvoiceState { get; set; }
        public int TotalCost { get; set; }

        public List<InvoiceItemDTO> Items { get; set; }
    }
}
