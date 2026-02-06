using Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels;
using System.Xml.Serialization;

namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models
{
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }

        [XmlAttribute(AttributeName = "s", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string S { get; set; }
    }
}
