using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Cms.GetCardAccountDetailInfo
{
    public interface IResponse
    {
        string RsCode { get; set; }
        string InputData { get; set; }
        string Message { get; set; }
        string CoreRSCode { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.CardAccountDetailInfo")]
    public class ResponseModel : IResponse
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
        public double CreditLimit { get; set; }
        [XmlElement(ElementName = "openToBuy")]
        public double OpenToBuy { get; set; }
        [XmlElement(ElementName = "mainDebitAmt")]
        public double MainDebitAmt { get; set; }
        [XmlElement(ElementName = "feeDebitAmt")]
        public double FeeDebitAmt { get; set; }
        [XmlElement(ElementName = "interestDebitAmt")]
        public double InterestDebitAmt { get; set; }
        [XmlElement(ElementName = "suspendDebitAmt")]
        public double SuspendDebitAmt { get; set; }
        [XmlElement(ElementName = "totalDebitAmt")]
        public double TotalDebitAmt { get; set; }
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }
        [XmlElement(ElementName = "mainFacilityAmt")]
        public double MainFacilityAmt { get; set; }
        [XmlElement(ElementName = "interestFacilityAmt")]
        public double InterestFacilityAmt { get; set; }
        [XmlElement(ElementName = "surchargeFacilityAmt")]
        public double SurchargeFacilityAmt { get; set; }
        [XmlElement(ElementName = "totalFacilityAmt")]
        public double TotalFacilityAmt { get; set; }
        [XmlElement(ElementName = "discountAmount")]
        public double DiscountAmount { get; set; }
        [XmlElement(ElementName = "totalPayableAmount")]
        public double TotalPayableAmount { get; set; }
        [XmlElement(ElementName = "totalPayableAmountWithoutDiscount")]
        public double TotalPayableAmountWithoutDiscount { get; set; }
        [XmlElement(ElementName = "lastStatementTotalDebitAndTotalInstallmentAmt")]
        public double LastStatementTotalDebitAndTotalInstallmentAmt { get; set; }
        [XmlElement(ElementName = "nextStatementTotalDebitAndTotalInstallmentAmt")]
        public double NextStatementTotalDebitAndTotalInstallmentAmt { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class FailedResponseModel : IResponse
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "coreRSCode")]
        public string CoreRSCode { get; set; }
    }
}
