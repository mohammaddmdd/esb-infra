using System.Xml.Serialization;

namespace Mediator.In.Core.CalculatePayaCommissionAndSendDateTime.Models
{
    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.ACHCommissionAndSendTimeReturnVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "sendDateToCentralBank")]
        public string SendDateToCentralBank { get; set; }
        [XmlElement(ElementName = "sendTimeToCentralBank")]
        public string SendTimeToCentralBank { get; set; }
        [XmlElement(ElementName = "commissionAmount")]
        public string CommissionAmount { get; set; }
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