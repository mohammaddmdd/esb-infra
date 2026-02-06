using System;

namespace Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResponseModels
{
    public class ResponsePodInvoiceBill
    {
        public Decimal? Amount { get; set; }

        public string BillId { get; set; }

        public string PayId { get; set; }

        public string Date { get; set; }

        public string Info { get; set; }
    }
}
