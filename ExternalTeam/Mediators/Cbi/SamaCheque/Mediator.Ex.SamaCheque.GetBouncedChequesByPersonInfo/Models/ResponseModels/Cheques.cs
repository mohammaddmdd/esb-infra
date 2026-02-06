
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels
{
	[XmlRoot(ElementName = "Cheques", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
	public class Cheques
	{
		[XmlElement(ElementName = "BouncedChequeCustomerModel", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public List<BouncedChequeCustomerModel> BouncedChequeCustomerModel { get; set; }
	}
}
