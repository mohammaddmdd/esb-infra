using System.Xml.Serialization;

namespace Mediator.In.Core.GetGroupDepositAmount.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositGroupInfoVO")]
    public class DepositGroupInfoVO
    {

        [XmlElement(ElementName = "currencyName")]
        public string CurrencyName { get; set; }

        [XmlElement(ElementName = "currencyISOCode")]
        public string CurrencyISOCode { get; set; }

        [XmlElement(ElementName = "currencySwiftCode")]
        public string CurrencySwiftCode { get; set; }

        [XmlElement(ElementName = "currentAmount")]
        public string CurrentAmount { get; set; }

        [XmlElement(ElementName = "currentWithdrawableAmount")]
        public string CurrentWithdrawableAmount { get; set; }

        [XmlElement(ElementName = "blockedAccountAmount")]
        public string BlockedAccountAmount { get; set; }

        [XmlElement(ElementName = "interestBlockedAccountAmount")]
        public string InterestBlockedAccountAmount { get; set; }

        [XmlElement(ElementName = "totalAvailableAmount")]
        public string TotalAvailableAmount { get; set; }
    }

    [XmlRoot(ElementName = "depositGroupInfoVOList")]
    public class DepositGroupInfoVOList
    {

        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositGroupInfoVO")]
        public List<DepositGroupInfoVO> DepositGroupInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositGroupInfoReturnVO")]
    public class DepositGroupInfoReturnVO
    {

        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }

        [XmlElement(ElementName = "depositGroupInfoVOList")]
        public DepositGroupInfoVOList DepositGroupInfoVOList { get; set; }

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

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositGroupInfoReturnVO")]
        public List<DepositGroupInfoReturnVO> DepositGroupInfoReturnVO { get; set; }
    }
}
