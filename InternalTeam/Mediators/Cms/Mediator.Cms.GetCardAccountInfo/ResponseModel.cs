using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Cms.GetCardAccountInfo
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardAccountDetailInfo")]
    public class ResponseModel
    {

        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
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
    }
}

