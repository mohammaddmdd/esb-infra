using System.Xml.Serialization;

namespace Mediator.Pol.PolPain009.Models
{
    [XmlRoot(ElementName = "com.fanap.cms.service.valueobjects.ResponseVO")]
    public class Response 
    {
		[XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "inputData")]
        public string InputData { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }

        [XmlElement(ElementName = "coreRsCode")]
        public string CoreRsCode { get; set; }
    }    
}

