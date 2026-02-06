using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.IntlMig.CustomerDepositsAmount.Models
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
        public bool? IsSpecial { get; set; }

        [XmlElement(ElementName = "withdrawRight")]
        public bool? WithdrawRight { get; set; }

        [XmlElement(ElementName = "depositRight")]
        public bool? DepositRight { get; set; }

        [XmlElement(ElementName = "canOverWithdraw")]
        public bool? CanOverWithdraw { get; set; }

        [XmlElement(ElementName = "hasSupporter")]
        public bool? HasSupporter { get; set; }

        [XmlElement(ElementName = "canOpenDeposit")]
        public bool? CanOpenDeposit { get; set; }

        [XmlElement(ElementName = "isExternal")]
        public bool? IsExternal { get; set; }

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
    public class TransferMoneyReturnVO : GeneralVO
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

        [XmlElement(ElementName = "withdrawRight")]
        public bool? WithdrawRight { get; set; }

        [XmlElement(ElementName = "blockedAccountAndInterestBlockedAccountAmount")]
        public string BlockedAccountAndInterestBlockedAccountAmount { get; set; }

        [XmlElement(ElementName = "mainAccountAmount")]
        public string MainAccountAmount { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.TransferMoneyReturnVO")]
        public TransferMoneyReturnVO TransferMoneyReturnVO { get; set; }
    }
}