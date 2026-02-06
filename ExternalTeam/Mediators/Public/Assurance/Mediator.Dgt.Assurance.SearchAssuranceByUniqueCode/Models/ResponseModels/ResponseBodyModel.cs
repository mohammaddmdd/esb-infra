using System.Xml.Serialization;

namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels
{
    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "CIIWSPolicyUniqeCodeResponse", Namespace = "http://tempuri.org/")]
        public CIIWSPolicyUniqeCodeResponse CIIWSPolicyUniqeCodeResponse { get; set; }
    }
}
