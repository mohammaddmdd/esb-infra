using System.Xml.Serialization;

namespace Mediator.Core.IsApproveTransferScore
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.TransferScoreRequestVO")]
    public class TransferScoreRequestVO
    {
        [XmlElement(ElementName = "identifier")]
        public string Identifier { get; set; }
        [XmlElement(ElementName = "statusValue")]
        public string StatusValue { get; set; }
        [XmlElement(ElementName = "statusCode")]
        public string StatusCode { get; set; }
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
