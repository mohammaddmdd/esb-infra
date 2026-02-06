using Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResponseModels;
using System;
using System.Collections.Generic;

namespace Mediator.Dgt.PodDgt.PodBillInquiry.Models.ResultModels
{
    public class ResultPodInvoiceBill
    {
        public Decimal? Amount { get; set; }

        public string BillId { get; set; }

        public string PayId { get; set; }

        public string Date { get; set; }

        public string Info { get; set; }

        internal static List<ResultPodInvoiceBill> Set(ResponsePodInvoiceBill data)
        {
            if (data == null)
                return null;

            return new List<ResultPodInvoiceBill>()
            {
                new ResultPodInvoiceBill
                {
                    Amount = data.Amount,
                    BillId = data.BillId,
                    PayId = data.PayId,
                    Info = data.Info,
                    Date = data.Date,
                }
            };
        }
    }
}
