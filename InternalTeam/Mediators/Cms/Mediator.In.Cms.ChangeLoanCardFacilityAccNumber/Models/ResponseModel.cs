using System.Xml.Serialization;

namespace Mediator.In.Cms.ChangeLoanCardFacilityAccNumber.Models
{
    public class ResponseModel
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "serviceRsCode")]
        public string ServiceRsCode { get; set; }

        [XmlElement(ElementName = "serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
    }
}