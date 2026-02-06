using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels
{
	[XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
	public class Error
	{
		[XmlElement(ElementName = "ErrorCode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string ErrorCode { get; set; }
		[XmlElement(ElementName = "Field", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string Field { get; set; }
	}
}
