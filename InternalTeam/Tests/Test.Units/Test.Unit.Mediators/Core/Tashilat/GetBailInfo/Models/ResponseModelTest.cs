using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.Tashilat.GetBailInfo.Models
{
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeVO")]
    public class ResponseModelTest
    {
        [XmlElement(ElementName = "guaranteeTypeCode")]
        public string GuaranteeTypeCode { get; set; }
        [XmlElement(ElementName = "guaranteeTypeName")]
        public string GuaranteeTypeName { get; set; }
        [XmlElement(ElementName = "guaranteeCode")]
        public string GuaranteeCode { get; set; }
        [XmlElement(ElementName = "cost")]
        public string Cost { get; set; }
        [XmlElement(ElementName = "cashAmount")]
        public string CashAmount { get; set; }
        [XmlElement(ElementName = "issueDate")]
        public string IssueDate { get; set; }
        [XmlElement(ElementName = "expireDate")]
        public string ExpireDate { get; set; }
        [XmlElement(ElementName = "stakeHolder")]
        public string StakeHolder { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
        [XmlElement(ElementName = "guaranteeStatusValue")]
        public string GuaranteeStatusValue { get; set; }
        [XmlElement(ElementName = "guaranteeStatusCode")]
        public string GuaranteeStatusCode { get; set; }
        [XmlElement(ElementName = "guaranteeFileStepValue")]
        public string GuaranteeFileStepValue { get; set; }
        [XmlElement(ElementName = "guaranteeFileStepCode")]
        public string GuaranteeFileStepCode { get; set; }
        [XmlElement(ElementName = "guaranteeCurrencyName")]
        public string GuaranteeCurrencyName { get; set; }
        [XmlElement(ElementName = "guaranteeCurrencyCode")]
        public string GuaranteeCurrencyCode { get; set; }
        [XmlElement(ElementName = "centralBankCode")]
        public string CentralBankCode { get; set; }
        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }
        [XmlElement(ElementName = "customerAddress")]
        public string CustomerAddress { get; set; }
        [XmlElement(ElementName = "thirdPartTitle")]
        public string ThirdPartTitle { get; set; }
        [XmlElement(ElementName = "customercertificateNumberOrRegisterationNumber")]
        public string CustomercertificateNumberOrRegisterationNumber { get; set; }
        [XmlElement(ElementName = "customerfatherNameOrCompanyType")]
        public string CustomerfatherNameOrCompanyType { get; set; }
        [XmlElement(ElementName = "customernationalCode")]
        public string CustomernationalCode { get; set; }
        [XmlElement(ElementName = "customerbirthDateOrRegisterDate")]
        public string CustomerbirthDateOrRegisterDate { get; set; }
        [XmlElement(ElementName = "customerbirthOrRegisterLocation")]
        public string CustomerbirthOrRegisterLocation { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }
}
