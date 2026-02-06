using System.Xml.Serialization;

namespace Mediator.In.Core.DetermineSatnaPodStatus.Models
{
    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.SatnaPodResultVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "transactionNumber")]
        public string TransactionNumber { get; set; }

        [XmlElement(ElementName = "totalCost")]
        public string TotalCost { get; set; }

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
