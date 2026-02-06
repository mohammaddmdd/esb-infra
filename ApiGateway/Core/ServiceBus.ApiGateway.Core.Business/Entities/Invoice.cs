using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class Invoice : Entity
    {
        public Invoice()
        {
            Items = new List<InvoiceItem>();
        }

        public int Id { get; set; }
        public int? RelatedInvoiceId { get; set; }
        public int ClientId { get; set; }
        public Client Client { get; set; }
        public InvoiceState InvoiceState { get; set; }
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public float DiscountPercentage { get; set; }
        public int TotalCost { get; set; }
        public int AgreedCost { get; set; }
        public List<InvoiceItem> Items { get; set; }
    }
}