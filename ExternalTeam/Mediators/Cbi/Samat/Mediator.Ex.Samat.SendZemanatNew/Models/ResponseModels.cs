using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.Ex.Samat.SendZemanatNew.Models.SubModels;

namespace Mediator.Ex.Samat.SendZemanatNew.Models
{	
	[XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
	public class Errors
	{
		[XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public List<ErrorResponse> Error { get; set; }
	}
	
	[XmlRoot(ElementName = "SendZemanatNewResult", Namespace = "http://tempuri.org/")]
	public class SendZemanatNewResult
	{
		[XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public Errors Errors { get; set; }
		[XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string HasError { get; set; }
		[XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string ReturnValue { get; set; }		
	}

	[XmlRoot(ElementName = "SendZemanatNewResponse", Namespace = "http://tempuri.org/")]
	public class SendZemanatNewResponse
	{
		[XmlElement(ElementName = "SendZemanatNewResult", Namespace = "http://tempuri.org/")]
		public SendZemanatNewResult SendZemanatNewResult { get; set; }		
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "SendZemanatNewResponse", Namespace = "http://tempuri.org/")]
		public SendZemanatNewResponse SendZemanatNewResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Response
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }		
	}
}
