using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models.ResponseModels;
using Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models.ResultModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.ModernBanking.VBank.InquiryInvoiceDepositBroker.Models
{
    internal class ResultData
    {
        public List<ResultInvoiceDepositBroker> InvoiceDepositBrokers { get; set; }

        public static ResultData Create(List<ResponseInvoiceDepositBroker> invoiceDepositBroker)
        {
            if (!(invoiceDepositBroker?.Any()).GetValueOrDefault(false))
                return null;

            return new ResultData()
            {
                InvoiceDepositBrokers = invoiceDepositBroker?.Select(ResultInvoiceDepositBroker.Create).ToList()
            };
        }
    }
}