using System.Xml.Serialization;

namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels
{
    [XmlRoot(ElementName = "CIIWSPolicyUniqeCodeResponse", Namespace = "http://tempuri.org/")]
    public class CIIWSPolicyUniqeCodeResponse
    {
        [XmlElement(ElementName = "CIIWSPolicyUniqeCodeResult", Namespace = "http://tempuri.org/")]
        public CIIWSPolicyUniqeCodeResult CIIWSPolicyUniqeCodeResult { get; set; }

        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }
}
