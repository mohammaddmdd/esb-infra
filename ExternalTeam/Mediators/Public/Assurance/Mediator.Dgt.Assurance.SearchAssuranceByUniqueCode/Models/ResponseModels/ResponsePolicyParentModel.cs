using System.Collections.Generic;
using System.Xml.Serialization;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels
{
    [XmlRoot(ElementName = "Policy", Namespace = "http://schemas.datacontract.org/2004/07/")]
    public class PolicyParent
    {
        [XmlElement(ElementName = "Policy", Namespace = "http://schemas.datacontract.org/2004/07/")]
        public List<Policy> Policy { get; set; }
    }
}
