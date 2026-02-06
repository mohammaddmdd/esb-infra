using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.Ex.Samat.GetEstelamZamen.Models.SubModels;

namespace Mediator.Ex.Samat.GetEstelamZamen.Models
{	
	[XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
	public class Errors
	{
		[XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public List<ErrorResponse> Error { get; set; }
	}
	
	[XmlRoot(ElementName = "EstelamZamenRows", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
	public class EstelamZamenRows
	{
		[XmlElement(ElementName = "EstelamZamenRow", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public List<EstelamZamenRowResponse> EstelamZamenRow { get; set; }
	}
	
	[XmlRoot(ElementName = "GetEstelamZamenResult", Namespace = "http://tempuri.org/")]
	public class GetEstelamZamenResult
	{
		[XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public Errors Errors { get; set; }
		[XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string HasError { get; set; }
		[XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public ReturnValueResponse ReturnValue { get; set; }		
	}

	[XmlRoot(ElementName = "GetEstelamZamenResponse", Namespace = "http://tempuri.org/")]
	public class GetEstelamZamenResponse
	{
		[XmlElement(ElementName = "GetEstelamZamenResult", Namespace = "http://tempuri.org/")]
		public GetEstelamZamenResult GetEstelamZamenResult { get; set; }		
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "GetEstelamZamenResponse", Namespace = "http://tempuri.org/")]
		public GetEstelamZamenResponse GetEstelamZamenResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Response
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }		
	}
}
