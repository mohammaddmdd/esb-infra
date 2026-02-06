using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Ex.Samat.SendTashilatGroup.Models
{
	[XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
	public class Error
	{
		[XmlElement(ElementName = "ErrorCd", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string ErrorCd { get; set; }
		[XmlElement(ElementName = "ErrorDsc", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string ErrorDsc { get; set; }
	}

	[XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
	public class Errors
	{
		[XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public List<Error> Error { get; set; }
	}

	[XmlRoot(ElementName = "SendTashilatGroupResult", Namespace = "http://tempuri.org/")]
	public class SendTashilatGroupResult
	{
		[XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public Errors Errors { get; set; }
		[XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public bool? HasError { get; set; }
		[XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public bool? ReturnValue { get; set; }
	}

	[XmlRoot(ElementName = "SendTashilatGroupResponse", Namespace = "http://tempuri.org/")]
	public class SendTashilatGroupResponse
	{
		[XmlElement(ElementName = "SendTashilatGroupResult", Namespace = "http://tempuri.org/")]
		public SendTashilatGroupResult SendTashilatGroupResult { get; set; }		
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "SendTashilatGroupResponse", Namespace = "http://tempuri.org/")]
		public SendTashilatGroupResponse SendTashilatGroupResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Envelope
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }	
	}
}
