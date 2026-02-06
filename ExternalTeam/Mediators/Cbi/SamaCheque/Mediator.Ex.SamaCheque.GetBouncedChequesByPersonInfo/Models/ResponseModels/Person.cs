using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels
{
	[XmlRoot(ElementName = "Person", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
	public class Person
	{
		[XmlElement(ElementName = "FirstName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string FirstName { get; set; }
		[XmlElement(ElementName = "LastName", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string LastName { get; set; }
		[XmlElement(ElementName = "NationalId", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string NationalId { get; set; }
		[XmlElement(ElementName = "PersonType", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string PersonType { get; set; }
	}
}
