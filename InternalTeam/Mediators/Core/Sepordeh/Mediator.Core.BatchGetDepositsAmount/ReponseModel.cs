using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Core.BatchGetDepositsAmount
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO")]
    public class DepositDetailAmountVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "currentAmount")]
        public string CurrentAmount { get; set; }
        [XmlElement(ElementName = "currentWithdrawAmount")]
        public string CurrentWithdrawAmount { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
    }

    [XmlRoot(ElementName = "depositDetailAmountList")]
    public class DepositDetailAmountList
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositDetailAmountVO")]
        public List<DepositDetailAmountVO> DepositDetailAmountVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositTotalAmountVO")]
    public class DepositTotalAmountVO
    {
        [XmlElement(ElementName = "totalCurrentAmount")]
        public string TotalCurrentAmount { get; set; }
        [XmlElement(ElementName = "totalCurrentWithdrawAmount")]
        public string TotalCurrentWithdrawAmount { get; set; }
        [XmlElement(ElementName = "depositDetailAmountList")]
        public DepositDetailAmountList DepositDetailAmountList { get; set; }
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
