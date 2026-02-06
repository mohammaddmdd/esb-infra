using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Core.GetBailInfo.Models
{
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeVO")]
    public class AuthenticityOfGuaranteeVO : GeneralVO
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

        [XmlElement(ElementName = "customerEconomicalCode")]
        public string CustomerEconomicalCode { get; set; }

        [XmlElement(ElementName = "guaranteeReferenceCurrencyName")]
        public string GuaranteeReferenceCurrencyName { get; set; }

        [XmlElement(ElementName = "stakeHolderIsReal")]
        public bool StakeHolderIsReal { get; set; }

        [XmlElement(ElementName = "stakeHolderNationalCode")]
        public string StakeHolderNationalCode { get; set; }

        [XmlElement(ElementName = "stakeHolderStateOwned")]
        public bool StakeHolderStateOwned { get; set; }

        [XmlElement(ElementName = "stakeHolderAddress")]
        public string StakeHolderAddress { get; set; }

        [XmlElement(ElementName = "stakeHolderPostalCode")]
        public string StakeHolderPostalCode { get; set; }

        [XmlElement(ElementName = "stakeHolderCustomerNumber")]
        public string StakeHolderCustomerNumber { get; set; }

        [XmlElement(ElementName = "customerIsReal")]
        public bool CustomerIsReal { get; set; }

        [XmlElement(ElementName = "guaranteeFileGamPapersInfoVO")]
        public GuaranteeGamPapersInfoVO GuaranteeGamPapersInfo { get; set; }

        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "guaranteeSecondaryCustomerInfoVOs")]
        public GuaranteeSecondaryCustomerInfoVOs GuaranteeSecondaryCustomerInfoVOs { get; set; }
    }

    public class GuaranteeGamPapersInfoVO
    {
        [XmlElement(ElementName = "purchaseInvoiceTopic")]
        public string PurchaseInvoiceTopic { get; set; }

        [XmlElement(ElementName = "purchaseInvoiceNumber")]
        public string PurchaseInvoiceNumber { get; set; }

        [XmlElement(ElementName = "purchaseInvoiceDate")]
        public string PurchaseInvoiceDate { get; set; }
    }

    [XmlRoot(ElementName = "guaranteeSecondaryCustomerInfoVOs")]
    public class GuaranteeSecondaryCustomerInfoVOs
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeSecondaryCustomerInfoVO")]
        public List<AuthenticityOfGuaranteeSecondaryCustomerInfoVO> AuthenticityOfGuaranteeSecondaryCustomerInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.AuthenticityOfGuaranteeSecondaryCustomerInfoVO")]
    public class AuthenticityOfGuaranteeSecondaryCustomerInfoVO
    {
        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }

        [XmlElement(ElementName = "customerAddress")]
        public string CustomerAddress { get; set; }

        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "customerEconomicalCode")]
        public string CustomerEconomicalCode { get; set; }

        [XmlElement(ElementName = "customerIsReal")]
        public string CustomerIsReal { get; set; }

        [XmlElement(ElementName = "customerFatherNameOrCompanyType")]
        public string CustomerFatherNameOrCompanyType { get; set; }

        [XmlElement(ElementName = "customerCertificateNumberOrRegistrationNumber")]
        public string CustomerCertificateNumberOrRegistrationNumber { get; set; }

        [XmlElement(ElementName = "customerNationalCode")]
        public string CustomerNationalCode { get; set; }

        [XmlElement(ElementName = "customerBirthDateOrRegisterDate")]
        public string CustomerBirthDateOrRegisterDate { get; set; }

        [XmlElement(ElementName = "customerBirthOrRegisterLocation")]
        public string CustomerBirthOrRegisterLocation { get; set; }
    }
}