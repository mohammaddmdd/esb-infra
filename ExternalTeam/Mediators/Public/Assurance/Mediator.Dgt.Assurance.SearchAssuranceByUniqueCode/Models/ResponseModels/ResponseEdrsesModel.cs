using System.Xml.Serialization;
namespace Mediator.Dgt.Assurance.SearchAssuranceByUniqueCode.Models.ResponseModels
{
	[XmlRoot(ElementName = "Edrses", Namespace = "http://schemas.datacontract.org/2004/07/")]
	public class Edrses
	{
		[XmlElement(ElementName = "Edrs", Namespace = "http://schemas.datacontract.org/2004/07/")]
		public Edrs Edrs { get; set; }
	}
}
