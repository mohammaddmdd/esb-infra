using System.Xml.Serialization;

namespace Mediator.Cms.Payment
{

    [XmlRoot(ElementName = "com.fanap.ccms.valueobjects.service.response.cardaccount.CardAccountDetailInfoResponseVO")]
    public class CardAccountDetailInfoResponseVO
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
        [XmlElement(ElementName = "creditLimit")]
        public string CreditLimit { get; set; }
        [XmlElement(ElementName = "openToBuy")]
        public string OpenToBuy { get; set; }
        [XmlElement(ElementName = "mainDebitAmt")]
        public string MainDebitAmt { get; set; }
        [XmlElement(ElementName = "feeDebitAmt")]
        public string FeeDebitAmt { get; set; }
        [XmlElement(ElementName = "interestDebitAmt")]
        public string InterestDebitAmt { get; set; }
        [XmlElement(ElementName = "suspendDebitAmt")]
        public string SuspendDebitAmt { get; set; }
        [XmlElement(ElementName = "totalDebitAmt")]
        public string TotalDebitAmt { get; set; }
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }
        [XmlElement(ElementName = "mainFacilityAmt")]
        public string MainFacilityAmt { get; set; }
        [XmlElement(ElementName = "interestFacilityAmt")]
        public string InterestFacilityAmt { get; set; }
        [XmlElement(ElementName = "surchargeFacilityAmt")]
        public string SurchargeFacilityAmt { get; set; }
        [XmlElement(ElementName = "totalFacilityAmt")]
        public string TotalFacilityAmt { get; set; }
        [XmlElement(ElementName = "discountAmount")]
        public string DiscountAmount { get; set; }
        [XmlElement(ElementName = "totalPayableAmount")]
        public string TotalPayableAmount { get; set; }
        [XmlElement(ElementName = "totalPayableAmountWithoutDiscount")]
        public string TotalPayableAmountWithoutDiscount { get; set; }
        [XmlElement(ElementName = "lastStatementTotalDebitAndTotalInstallmentAmt")]
        public string LastStatementTotalDebitAndTotalInstallmentAmt { get; set; }
        [XmlElement(ElementName = "nextStatementTotalDebitAndTotalInstallmentAmt")]
        public string NextStatementTotalDebitAndTotalInstallmentAmt { get; set; }
        [XmlElement(ElementName = "usedAmount")]
        public string UsedAmount { get; set; }
        [XmlElement(ElementName = "cardState")]
        public string CardState { get; set; }
        [XmlElement(ElementName = "cardStateCaption")]
        public string CardStateCaption { get; set; }
        [XmlElement(ElementName = "cardAccountState")]
        public string CardAccountState { get; set; }
        [XmlElement(ElementName = "cardAccountStateCaption")]
        public string CardAccountStateCaption { get; set; }
        [XmlElement(ElementName = "cardAccountPaymentDetailServiceVO")]
        public CardAccountPaymentDetailServiceVO CardAccountPaymentDetailService { get; set; }
        [XmlElement(ElementName = "totalPaymentAmt")]
        public string TotalPaymentAmt { get; set; }
        [XmlElement(ElementName = "creditMainDebitPaymentAmt")]
        public string CreditMainDebitPaymentAmt { get; set; }
        [XmlElement(ElementName = "creditInterestPaymentAmt")]
        public string CreditInterestPaymentAmt { get; set; }
        [XmlElement(ElementName = "creditFeePaymentAmt")]
        public string CreditFeePaymentAmt { get; set; }
        [XmlElement(ElementName = "creditLateInterestPaymentAmt")]
        public string CreditLateInterestPaymentAmt { get; set; }
        [XmlElement(ElementName = "creditSurchargePaymentAmt")]
        public string CreditSurchargePaymentAmt { get; set; }

        [XmlElement(ElementName = "totalFacilityPaymentAmt")]
        public string TotalFacilityPaymentAmt { get; set; }
        [XmlElement(ElementName = "mainFacilityPaymentAmt")]
        public string MainFacilityPaymentAmt { get; set; }
        [XmlElement(ElementName = "interestFacilityPaymentAmt")]
        public string InterestFacilityPaymentAmt { get; set; }
        [XmlElement(ElementName = "surchargeFacilityPaymentAmt")]
        public string SurchargeFacilityPaymentAmt { get; set; }
        [XmlElement(ElementName = "discountAmt")]
        public string DiscountAmt { get; set; }
        [XmlElement(ElementName = "extraPaymentAmt")]
        public string ExtraPaymentAmt { get; set; }
    }

    [XmlRoot(ElementName = "cardAccountPaymentDetailServiceVO")]
    public class CardAccountPaymentDetailServiceVO
    {
        [XmlElement(ElementName = "prevSurchargeAndLtInterest")]
        public string PrevSurchargeAndLtInterest { get; set; }
        [XmlElement(ElementName = "oldFee")]
        public string OldFee { get; set; }
        [XmlElement(ElementName = "oldInterest")]
        public string OldInterest { get; set; }
        [XmlElement(ElementName = "dueInterest")]
        public string DueInterest { get; set; }
        [XmlElement(ElementName = "oldCredit")]
        public string OldCredit { get; set; }
        [XmlElement(ElementName = "currentSurchargeAndLateInterest")]
        public string CurrentSurchargeAndLateInterest { get; set; }
        [XmlElement(ElementName = "currentFee")]
        public string CurrentFee { get; set; }
        [XmlElement(ElementName = "currentInterest")]
        public string CurrentInterest { get; set; }
        [XmlElement(ElementName = "currentCredit")]
        public string CurrentCredit { get; set; }
        [XmlElement(ElementName = "InstallmentAfterDueDate")]
        public string InstallmentAfterDueDate { get; set; }
        [XmlElement(ElementName = "InstallmentBeforeDueDate")]
        public string InstallmentBeforeDueDate { get; set; }
        [XmlElement(ElementName = "beforeDueDateInterest")]
        public string BeforeDueDateInterest { get; set; }
        [XmlElement(ElementName = "minimumPayment")]
        public string MinimumPayment { get; set; }
    }
}
