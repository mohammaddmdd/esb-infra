using Mediator.In.Cms.CardAccountPaymentsList.Models.ResponseModels;

namespace Mediator.In.Cms.CardAccountPaymentsList.Models.ResultModels
{
    public class ResultPaymentsList
    {

        public string BranchCode { get; set; }

        public int? PaymentType { get; set; }

        public string PayerName { get; set; }

        public string PaymentDate { get; set; }

        public string DepositNumber { get; set; }

        public string TotalFacilityPaymentAmount { get; set; }

        public string MainFacilityPaymentAmount { get; set; }

        public string InterestFacilityPaymentAmount { get; set; }

        public string SurchargeFacilityPaymentAmount { get; set; }

        public string DiscountAmount { get; set; }

        public string ExtraPaymentAmount { get; set; }

        public string TotalPaymentAmount { get; set; }

        public string CreditMainDebitPaymentAmount { get; set; }

        public string CreditInterestPaymentAmount { get; set; }

        public string CreditFeePaymentAmount { get; set; }

        public string CreditLateInterestPaymentAmount { get; set; }

        public string CreditSurchargePaymentAmount { get; set; }

        public static ResultPaymentsList Create(ResponsePaymentsList data)
        {
            if (data == null)
                return null;

            return new ResultPaymentsList()
            {
                BranchCode = data.BranchCode,
                CreditFeePaymentAmount = data.CreditFeePaymentAmt,
                CreditInterestPaymentAmount = data.CreditInterestPaymentAmt,
                CreditLateInterestPaymentAmount = data.CreditLateInterestPaymentAmt,
                CreditMainDebitPaymentAmount = data.CreditMainDebitPaymentAmt,
                CreditSurchargePaymentAmount = data.CreditSurchargePaymentAmt,
                DepositNumber = data.DepositNumber,
                DiscountAmount = data.DiscountAmt,
                ExtraPaymentAmount = data.ExtraPaymentAmt,
                InterestFacilityPaymentAmount = data.InterestFacilityPaymentAmt,
                MainFacilityPaymentAmount = data.MainFacilityPaymentAmt,
                PayerName = data.PayerName,
                PaymentDate = data.PaymentDate,
                PaymentType = data.PaymentType,
                SurchargeFacilityPaymentAmount = data.SurchargeFacilityPaymentAmt,
                TotalFacilityPaymentAmount = data.TotalFacilityPaymentAmt,
                TotalPaymentAmount = data.TotalPaymentAmt
            };
        }

    }
}