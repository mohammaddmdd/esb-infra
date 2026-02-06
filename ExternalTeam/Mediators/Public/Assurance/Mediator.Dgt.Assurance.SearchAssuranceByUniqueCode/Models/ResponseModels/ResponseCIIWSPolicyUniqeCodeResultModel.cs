using System.Xml.Serialization;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels
{
    [XmlRoot(ElementName = "CIIWSPolicyUniqeCodeResult", Namespace = "http://tempuri.org/")]
    public class CIIWSPolicyUniqeCodeResult
    {

        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public Error Error { get; set; }

        [XmlElement(ElementName = "Policy", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public PolicyParent Policy { get; set; }

        [XmlAttribute(AttributeName = "a", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string A { get; set; }

        [XmlAttribute(AttributeName = "i", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string I { get; set; }
    }
}
