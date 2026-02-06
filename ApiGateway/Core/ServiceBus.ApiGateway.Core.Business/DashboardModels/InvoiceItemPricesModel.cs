using System;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class InvoiceItemPricesModel
    {
        public DateTime FromDate { get; set; }
        public DateTime ToDate { get; set; }
        public int Price { get; set; }
        public int Count { get; set; }
    }
}