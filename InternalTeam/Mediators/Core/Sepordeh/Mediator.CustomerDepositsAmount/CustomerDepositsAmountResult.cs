using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.ComponentModel;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace Mediator.CustomerDepositsAmount
{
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
        public otherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "currencyVO")]
    public class CurrencyVO
    {
        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }
        [XmlElement(ElementName = "currencyISOCode")]
        public string CurrencyISOCode { get; set; }
        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
    public class TransferMoneyReturnVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "depositType")]
        public DepositType DepositType { get; set; }
        [XmlElement(ElementName = "currentAmount")]
        public string CurrentAmount { get; set; }
        [XmlElement(ElementName = "currentWithdrawableAmount")]
        public string CurrentWithdrawableAmount { get; set; }
        [XmlElement(ElementName = "currencyVO")]
        public CurrencyVO CurrencyVO { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public TransferMoneyReturnVO TransferMoneyReturnVO { get; set; }
    }
}