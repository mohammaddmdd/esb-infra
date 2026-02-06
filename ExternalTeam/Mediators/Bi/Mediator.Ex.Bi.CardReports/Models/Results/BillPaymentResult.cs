using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using Mediator.Ex.Bi.CardReports.Models.Responses;

namespace Mediator.Ex.Bi.CardReports.Models.Results
{
    public class BillPaymentResult : ResultData
    {
        [Description("شماره کارت")]
        public string CardNumber { get; set; }

        [Description("شناسه قبض")]
        public string BillId { get; set; }

        [Description("شناسه پرداخت")]
        public string BillPaymentId { get; set; }

        [Description("کد سازمان")]
        public string CompanyCode { get; set; }

        [Description("نام سازمان")]
        public string CompanyName { get; set; }

        internal static List<ResultData> Create(BillPaymentData[] billPayments)
        {
            if (billPayments == null || !billPayments.Any()) return null;
            var result = new List<ResultData>();
            foreach (var billPayment in billPayments)
            {
                result.Add(new BillPaymentResult
                {
                    Amount = billPayment.Amount,
                    BillId = billPayment.BillId,
                    CompanyCode = billPayment.BillOrganizationCode,
                    CompanyName = billPayment.BillOrganizationName,
                    BillPaymentId = billPayment.BillPaymentId,
                    CardNumber = billPayment.CardNumber,
                    IsSuccess = billPayment.IsSuccessName,
                    ReferenceNumber = billPayment.ReferenceNumber,
                    SequenceNumber = billPayment.SequenceNumber,
                    TerminalType = billPayment.TerminalTypeName,
                    TransactionDate = billPayment.TransactionDate,
                    TransactionType = billPayment.TransactionTypeName
                });
            }
            return result;
        }
    }
}
