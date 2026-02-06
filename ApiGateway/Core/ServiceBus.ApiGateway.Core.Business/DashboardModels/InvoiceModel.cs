using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class InvoiceModel
    {
        public InvoiceModel()
        {
            Items = new List<InvoiceItemModel>();
        }

        public List<InvoiceItemModel> Items { get; set; }
        public InvoiceState State { get; set; }
        public string ClientName { get; set; }
        public int ClientId { get; set; }
        public float Discount { get; set; }
        public int AgreedCost { get; set; }
        public DateTime ToDate { get; set; }
        public DateTime FromDate { get; set; }
        public int InvoiceId { get; set; }
        public int TotalCost { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
    }
}