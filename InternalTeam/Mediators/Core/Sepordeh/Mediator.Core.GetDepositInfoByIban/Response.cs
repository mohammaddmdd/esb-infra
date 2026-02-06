using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Core.GetDepositInfoByIban
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CurrencyVO")]
    public class CurrencyVO
    {
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "currencyISOCode")]
        public string CurrencyISOCode { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
    }

    [XmlRoot(ElementName = "currencyVOs")]
    public class CurrencyVOs
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CurrencyVO")]
        public CurrencyVO CurrencyVO { get; set; }
    }

    [XmlRoot(ElementName = "depositType")]
    public class DepositType
    {
        [XmlElement(ElementName = "number")]
        public string Number { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "depositTypeKind")]
        public string DepositTypeKind { get; set; }
        [XmlElement(ElementName = "isSpecial")]
        public string IsSpecial { get; set; }
        [XmlElement(ElementName = "withdrawRight")]
        public string WithdrawRight { get; set; }
        [XmlElement(ElementName = "depositRight")]
        public string DepositRight { get; set; }
        [XmlElement(ElementName = "canOverWithdraw")]
        public string CanOverWithdraw { get; set; }
        [XmlElement(ElementName = "hasSupporter")]
        public string HasSupporter { get; set; }
        [XmlElement(ElementName = "canOpenDeposit")]
        public string CanOpenDeposit { get; set; }
        [XmlElement(ElementName = "isExternal")]
        public string IsExternal { get; set; }
        [XmlElement(ElementName = "parentNumber")]
        public string ParentNumber { get; set; }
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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO")]
    public class CustomerRelationInfoVO
    {
        [XmlElement(ElementName = "customerName")]
        public string CustomerName { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "portion")]
        public string Portion { get; set; }
        [XmlElement(ElementName = "type")]
        public string Type { get; set; }
        [XmlElement(ElementName = "typeCode")]
        public string TypeCode { get; set; }
        [XmlElement(ElementName = "signType")]
        public string SignType { get; set; }
    }

    [XmlRoot(ElementName = "customerRelationInfos")]
    public class CustomerRelationInfos
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerRelationInfoVO")]
        public List<CustomerRelationInfoVO> CustomerRelationInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.domain.shared.CategoryElement")]
    public class CategoryElement
    {
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
    }

    [XmlRoot(ElementName = "withdrawTools")]
    public class WithdrawTools
    {
        [XmlElement(ElementName = "com.fanap.domain.shared.CategoryElement")]
        public List<CategoryElement> CategoryElement { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.domain.shared.ConstantCategoryElement")]
    public class ConstantCategoryElement
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "version")]
        public string Version { get; set; }
    }

    [XmlRoot(ElementName = "withdrawToolsElements")]
    public class WithdrawToolsElements
    {
        [XmlElement(ElementName = "com.fanap.domain.shared.ConstantCategoryElement")]
        public List<ConstantCategoryElement> ConstantCategoryElement { get; set; }
    }

    [XmlRoot(ElementName = "entry")]
    public class Entry
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "otherValues")]
    public class OtherValues
    {
        [XmlElement(ElementName = "entry")]
        public List<Entry> Entry { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositGeneralInfo")]
    public class DepositGeneralInfo
    {
        [XmlElement(ElementName = "currencyVOs")]
        public CurrencyVOs CurrencyVOs { get; set; }
        [XmlElement(ElementName = "depositName")]
        public string DepositName { get; set; }
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "depositType")]
        public DepositType DepositType { get; set; }
        [XmlElement(ElementName = "customerRelationInfos")]
        public CustomerRelationInfos CustomerRelationInfos { get; set; }
        [XmlElement(ElementName = "withdrawTools")]
        public WithdrawTools WithdrawTools { get; set; }
        [XmlElement(ElementName = "withdrawToolsElements")]
        public WithdrawToolsElements WithdrawToolsElements { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public OtherValues OtherValues { get; set; }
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
