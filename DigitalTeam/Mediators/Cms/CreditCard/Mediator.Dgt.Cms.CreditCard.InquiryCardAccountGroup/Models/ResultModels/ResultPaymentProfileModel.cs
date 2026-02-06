using Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResultModels
{
    public class ResultPaymentProfile
    {
        public string Name { get; set; }

        public string PaymentOrder { get; set; }

        public long? Code { get; set; }

        public ResultAutoDebitPaymentProfile AutoDebitPaymentProfile { get; set; }

        public bool? LimitCreditTransferTransactions { get; set; }

        public string MinimumPaymentFormula { get; set; }

        public static ResultPaymentProfile Create(ResponsePaymentProfile data)
        {
            if (data is null)
                return null;

            return new ResultPaymentProfile()
            {
                Code = data.Code,
                Name = data.Name,
                PaymentOrder = data.PaymentOrder,
                LimitCreditTransferTransactions = data.LimitCreditTransferTransactions,
                MinimumPaymentFormula = data.MinimumPaymentFormulaStr,
                AutoDebitPaymentProfile = ResultAutoDebitPaymentProfile.Create(data.AutoDebitPaymentProfile),
            };
        }
    }
}
