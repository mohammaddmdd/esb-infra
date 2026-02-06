using System.Xml.Serialization;

namespace Mediator.Core.GetDepositSmsInfo
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.DepositLightSmsInfoVO")]
    public class DepositLightSmsInfoVo
    {
        [XmlElement(ElementName = "sendSmsForDebtor")]
        public string SendSmsForDebtor { get; set; }
        [XmlElement(ElementName = "sendSmsForCreditor")]
        public string SendSmsForCreditor { get; set; }
        [XmlElement(ElementName = "smsCreditorAmountFrom")]
        public string SmsCreditorAmountFrom { get; set; }
        [XmlElement(ElementName = "smsCreditorAmountTo")]
        public string SmsCreditorAmountTo { get; set; }
        [XmlElement(ElementName = "smsDebtorAmountFrom")]
        public string SmsDebtorAmountFrom { get; set; }
        [XmlElement(ElementName = "smsDebtorAmountTo")]
        public string SmsDebtorAmountTo { get; set; }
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
