using System.Xml.Serialization;

namespace Mediator.Core.DepositSmsStatusCorrection
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.CheckDepositSmsInfoChangeVO")]
    public class CheckDepositSmsInfoChangeVO
    {
        [XmlElement(ElementName = "isDepositSmsCreditorAmountFromChanged")]
        public string IsDepositSmsCreditorAmountFromChanged { get; set; }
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
