using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetCustomerDepositInfoLight.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CurrencyInfoVO")]
    public class CurrencyInfoVO
    {
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
        [XmlElement(ElementName = "availableAmount")]
        public string AvailableAmount { get; set; }
        [XmlElement(ElementName = "actualAmount")]
        public string ActualAmount { get; set; }
        [XmlElement(ElementName = "depositCurrencyState")]
        public string DepositCurrencyState { get; set; }
    }

    [XmlRoot(ElementName = "currencyInfo")]
    public class CurrencyInfo
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CurrencyInfoVO")]
        public List<CurrencyInfoVO> CurrencyInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "withdrawTools")]
    public class WithdrawTools
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.SignerInfoVO")]
    public class SignerInfoVO
    {
        [XmlElement(ElementName = "portion")]
        public string Portion { get; set; }


        [XmlElement(ElementName = "customerRelationWithDepositPersian")]
        public string CustomerRelationWithDepositPersian { get; set; }
        [XmlElement(ElementName = "customerRelationWithDepositEnglish")]
        public string CustomerRelationWithDepositEnglish { get; set; }
        [XmlElement(ElementName = "fullName")]
        public string FullName { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "zoneActivityTypeCode")]
        public string ZoneActivityTypeCode { get; set; }
        
    }

    [XmlRoot(ElementName = "signerInfo")]
    public class SignerInfo
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.SignerInfoVO")]
        public List<SignerInfoVO> SignerInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerDepositInfoLightVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "mainCustomerNumber")]
        public string MainCustomerNumber { get; set; }
        [XmlElement(ElementName = "depositTitle")]
        public string DepositTitle { get; set; }
        [XmlElement(ElementName = "depositTypeNumber")]
        public string DepositTypeNumber { get; set; }
        [XmlElement(ElementName = "depositTypeTitle")]
        public string DepositTypeTitle { get; set; }
        [XmlElement(ElementName = "depositState")]
        public string DepositState { get; set; }
        [XmlElement(ElementName = "currencyInfo")]
        public CurrencyInfo CurrencyInfo { get; set; }
        [XmlElement(ElementName = "withdrawRight")]
        public string WithdrawRight { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
        [XmlElement(ElementName = "depositIban")]
        public string DepositIban { get; set; }
        [XmlElement(ElementName = "isSpecial")]
        public string IsSpecial { get; set; }
        [XmlElement(ElementName = "isLongTerm")]
        public string IsLongTerm { get; set; }
        [XmlElement(ElementName = "openingDate")]
        public string OpeningDate { get; set; }
        [XmlElement(ElementName = "withdrawTools")]
        public WithdrawTools WithdrawTools { get; set; }
        [XmlElement(ElementName = "followCode")]
        public string FollowCode { get; set; }
        [XmlElement(ElementName = "signerInfo")]
        public SignerInfo SignerInfo { get; set; }
        [XmlElement(ElementName = "depositOldIban")]
        public string DepositOldIban { get; set; }
        [XmlElement(ElementName = "isActive")]
        public string IsActive { get; set; }
    }
}