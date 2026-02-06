using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Ex.Macna.BillInfo.Models
{
    public class OutputRequest
    {
        public static List<KeyValuePair<string, string>> Create(InputRequest inputRequest)
        {
            if (inputRequest is null) return null;

            var output = new List<KeyValuePair<string, string>>()
            {
                new KeyValuePair<string, string>("trace",inputRequest.Trace.ToSafeString()),
                new KeyValuePair<string, string>("request_date",inputRequest.RequestDate),
                new KeyValuePair<string, string>("function_code",inputRequest.FunctionCode),
                new KeyValuePair<string, string>("billing_period",inputRequest.BillingPeriod.ToSafeString()),
                new KeyValuePair<string, string>("macna_code",inputRequest.MacnaCode.ToSafeString()),
                new KeyValuePair<string, string>("pan",inputRequest.Pan),
                new KeyValuePair<string, string>("bill_date",inputRequest.BillDate),
                new KeyValuePair<string, string>("payment_due",inputRequest.PaymentDue),
                new KeyValuePair<string, string>("minimum_payment",inputRequest.MinimumPayment.ToSafeString()),
                new KeyValuePair<string, string>("used_credit",inputRequest.UsedCredit.ToSafeString()),
                new KeyValuePair<string, string>("line_of_credit",inputRequest.LineOfCredit.ToSafeString()),
                new KeyValuePair<string, string>("debit_purchase",inputRequest.DebitPurchase.ToSafeString()),
                new KeyValuePair<string, string>("debit_interest",inputRequest.DebitInterest.ToSafeString()),
                new KeyValuePair<string, string>("debit_penalty",inputRequest.DebitPenalty.ToSafeString()),
                new KeyValuePair<string, string>("debit_charge",inputRequest.DebitCharge.ToSafeString()),
                new KeyValuePair<string, string>("debit_fee",inputRequest.DebitFee.ToSafeString()),
                new KeyValuePair<string, string>("paid_purchase",inputRequest.PaidPurchase.ToSafeString()),
                new KeyValuePair<string, string>("paid_interest",inputRequest.PaidInterest.ToSafeString()),
                new KeyValuePair<string, string>("paid_penalty",inputRequest.PaidPenalty.ToSafeString()),
                new KeyValuePair<string, string>("paid_charge",inputRequest.PaidCharge.ToSafeString()),
                new KeyValuePair<string, string>("paid_fee",inputRequest.PaidFee.ToSafeString()),
                new KeyValuePair<string, string>("discount",inputRequest.Discount.ToSafeString()),
                new KeyValuePair<string, string>("transactions_count",inputRequest.TransactionsCount.ToSafeString()),
                new KeyValuePair<string, string>("total_purchase",inputRequest.TotalPurchase.ToSafeString()),
                new KeyValuePair<string, string>("debit_suspended",inputRequest.DebitSuspended.ToSafeString()),
                new KeyValuePair<string, string>("debit_postponed",inputRequest.DebitPostponed.ToSafeString()),
                new KeyValuePair<string, string>("debit_doubtful",inputRequest.DebitDoubtful.ToSafeString()),
                new KeyValuePair<string, string>("refund_period",inputRequest.RefundPeriod.ToSafeString()),
            };

            return output;
        }
    }
}
