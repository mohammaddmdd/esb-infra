using System.Xml.Serialization;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels
{
    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/")]
    public class Error
    {
        [XmlAttribute(AttributeName = "b", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string B { get; set; }

        [XmlElement(ElementName = "KeyValueOfstringstring", Namespace = "http://schemas.microsoft.com/2003/10/Serialization/Arrays")]
        public KeyValueOfstringstring KeyValueOfstringstring { get; set; }
    }
}
