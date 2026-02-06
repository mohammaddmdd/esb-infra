using System.Xml.Serialization;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels
{
    [XmlRoot(ElementName = "Losses", Namespace = "http://schemas.datacontract.org/2004/07/")]
    public class Losses
    {
        [XmlElement(ElementName = "Los", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public Los Los { get; set; }
    }
}
