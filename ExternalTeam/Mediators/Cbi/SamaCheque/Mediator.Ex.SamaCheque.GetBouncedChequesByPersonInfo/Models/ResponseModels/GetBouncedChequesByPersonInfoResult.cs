using System;
using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.GetBouncedChequesByPersonInfo.Models.ResponseModels
{
	[XmlRoot(ElementName = "GetBouncedChequesByPersonInfoResult", Namespace = "http://tempuri.org/")]
	public class GetBouncedChequesByPersonInfoResult
	{
		[XmlElement(ElementName = "ErrorList", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public ErrorList ErrorList { get; set; }
		[XmlElement(ElementName = "IsValid", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string IsValid { get; set; }
		[XmlElement(ElementName = "RequestDateTime", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string RequestDateTime { get; set; }
		[XmlElement(ElementName = "RequestInfo", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string RequestInfo { get; set; }
		[XmlElement(ElementName = "Cheques", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public Cheques Cheques { get; set; }
		[XmlElement(ElementName = "Person", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public Person Person { get; set; }
	}
}
