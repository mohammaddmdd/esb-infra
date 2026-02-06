using Newtonsoft.Json;

namespace Mediator.In.Cms.InquiryPaymentCredit.Models
{
    public class ResultDataModel
    {
        public string CardHolderFullName { get; set; }

        public string CustomerNumber { get; set; }

        public string PayerName { get; set; }

        public string DepositNumber { get; set; }

        public string PaymentDate { get; set; }

        public int PaymentType { get; set; }

        public string TotalPaymentAmt { get; set; }

        public string CreditMainDebitPaymentAmt { get; set; }

        public string CreditInterestPaymentAmt { get; set; }

        public string CreditFeePaymentAmt { get; set; }

        public string CreditLateInterestPaymentAmt { get; set; }

        public string CreditSurchargePaymentAmt { get; set; }

        public string TotalFacilityPaymentAmt { get; set; }

        public string MainFacilityPaymentAmt { get; set; }

        public string InterestFacilityPaymentAmt { get; set; }

        public string SurchargeFacilityPaymentAmt { get; set; }

        public string DiscountAmt { get; set; }

        public string ExtraPaymentAmt { get; set; }

        public string BranchCode { get; set; }

        public string TotalForgivenessAmount { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SupportDepositNumber { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string SupportDepositAmount { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string TransactionType { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                CardHolderFullName = responseModel.CardHolderFullName,
                CustomerNumber = responseModel.CustomerNumber,
                PayerName = responseModel.PayerName,
                DepositNumber = responseModel.DepositNumber,
                PaymentDate = responseModel.PaymentDate,
                PaymentType = responseModel.PaymentType,
                TotalPaymentAmt = responseModel.TotalPaymentAmt,
                CreditMainDebitPaymentAmt = responseModel.CreditMainDebitPaymentAmt,
                CreditInterestPaymentAmt = responseModel.CreditInterestPaymentAmt,
                CreditFeePaymentAmt = responseModel.CreditFeePaymentAmt,
                CreditLateInterestPaymentAmt = responseModel.CreditLateInterestPaymentAmt,
                CreditSurchargePaymentAmt = responseModel.CreditSurchargePaymentAmt,
                TotalFacilityPaymentAmt = responseModel.TotalFacilityPaymentAmt,
                MainFacilityPaymentAmt = responseModel.MainFacilityPaymentAmt,
                InterestFacilityPaymentAmt = responseModel.InterestFacilityPaymentAmt,
                SurchargeFacilityPaymentAmt = responseModel.SurchargeFacilityPaymentAmt,
                DiscountAmt = responseModel.DiscountAmt,
                ExtraPaymentAmt = responseModel.ExtraPaymentAmt,
                BranchCode = responseModel.BranchCode,
                TotalForgivenessAmount = responseModel.TotalForgivenessAmt,
                SupportDepositNumber = responseModel.SupportDepositNumber,
                SupportDepositAmount = responseModel.SupportDepositAmt,
                TransactionType = responseModel.TransactionType,
            };
        }
    }
}
