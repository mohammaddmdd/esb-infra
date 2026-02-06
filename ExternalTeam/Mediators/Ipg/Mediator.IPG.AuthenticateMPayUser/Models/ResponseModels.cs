using System.Xml.Serialization;

namespace Mediator.IPG.AuthenticateMPayUser.Models
{

	[XmlRoot(ElementName = "AuthenticateMPayUserResult", Namespace = "http://gateway.fanap.co.ir/")]
	public class AuthenticateMPayUserResult
	{
		[XmlElement(ElementName = "IsSuccess", Namespace = "http://gateway.fanap.co.ir/")]
		public bool IsSuccess { get; set; }
		[XmlElement(ElementName = "ResultData", Namespace = "http://gateway.fanap.co.ir/")]
		public string ResultData { get; set; }
		[XmlElement(ElementName = "Message", Namespace = "http://gateway.fanap.co.ir/")]
		public string Message { get; set; }
		[XmlElement(ElementName = "SeqNumber", Namespace = "http://gateway.fanap.co.ir/")]
		public string SeqNumber { get; set; }
		[XmlElement(ElementName = "RefrenceNumber", Namespace = "http://gateway.fanap.co.ir/")]
		public string RefrenceNumber { get; set; }
		[XmlElement(ElementName = "Result", Namespace = "http://gateway.fanap.co.ir/")]
		public string Result { get; set; }
	}

	[XmlRoot(ElementName = "AuthenticateMPayUserResponse", Namespace = "http://gateway.fanap.co.ir/")]
	public class AuthenticateMPayUserResponse
	{
		[XmlElement(ElementName = "AuthenticateMPayUserResult", Namespace = "http://gateway.fanap.co.ir/")]
		public AuthenticateMPayUserResult AuthenticateMPayUserResult { get; set; }		
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "AuthenticateMPayUserResponse", Namespace = "http://gateway.fanap.co.ir/")]
		public AuthenticateMPayUserResponse AuthenticateMPayUserResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Response
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }			
	}
}
