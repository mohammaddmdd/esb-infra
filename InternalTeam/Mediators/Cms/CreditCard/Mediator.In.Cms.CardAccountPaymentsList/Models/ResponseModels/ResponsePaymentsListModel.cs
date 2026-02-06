using Newtonsoft.Json;

namespace Mediator.In.Cms.CardAccountPaymentsList.Models.ResponseModels
{
    public class ResponsePaymentsList
    {

        [JsonProperty("branchCode")]
        public string BranchCode { get; set; }

        [JsonProperty("paymentType")]
        public int? PaymentType { get; set; }

        [JsonProperty("payerName")]
        public string PayerName { get; set; }

        [JsonProperty("paymentDate")]
        public string PaymentDate { get; set; }

        [JsonProperty("depositNumber")]
        public string DepositNumber { get; set; }

        [JsonProperty("totalFacilityPaymentAmt")]
        public string TotalFacilityPaymentAmt { get; set; }

        [JsonProperty("mainFacilityPaymentAmt")]
        public string MainFacilityPaymentAmt { get; set; }

        [JsonProperty("interestFacilityPaymentAmt")]
        public string InterestFacilityPaymentAmt { get; set; }

        [JsonProperty("surchargeFacilityPaymentAmt")]
        public string SurchargeFacilityPaymentAmt { get; set; }

        [JsonProperty("discountAmt")]
        public string DiscountAmt { get; set; }

        [JsonProperty("extraPaymentAmt")]
        public string ExtraPaymentAmt { get; set; }

        [JsonProperty("totalPaymentAmt")]
        public string TotalPaymentAmt { get; set; }

        [JsonProperty("creditMainDebitPaymentAmt")]
        public string CreditMainDebitPaymentAmt { get; set; }

        [JsonProperty("creditInterestPaymentAmt")]
        public string CreditInterestPaymentAmt { get; set; }

        [JsonProperty("creditFeePaymentAmt")]
        public string CreditFeePaymentAmt { get; set; }

        [JsonProperty("creditLateInterestPaymentAmt")]
        public string CreditLateInterestPaymentAmt { get; set; }

        [JsonProperty("creditSurchargePaymentAmt")]
        public string CreditSurchargePaymentAmt { get; set; }

    }
}