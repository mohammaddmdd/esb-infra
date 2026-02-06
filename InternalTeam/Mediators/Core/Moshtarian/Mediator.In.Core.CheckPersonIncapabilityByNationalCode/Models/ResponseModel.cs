using System.Xml.Serialization;

namespace Mediator.In.Core.CheckPersonIncapabilityByNationalCode.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.PersonIncapabilityVO")]
    public class PersonIncapabilityVO
    {
        [XmlElement(ElementName = "isInList")]
        public bool IsInList { get; set; }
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

