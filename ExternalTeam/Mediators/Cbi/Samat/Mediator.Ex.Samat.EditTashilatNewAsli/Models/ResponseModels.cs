using System.Xml.Serialization;
using System.Collections.Generic;
using Mediator.Ex.Samat.EditTashilatNewAsli.Models.SubModels;

namespace Mediator.Ex.Samat.EditTashilatNewAsli.Models
{    
	[XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
	public class Errors
	{
		[XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public List<ErrorResponse> Error { get; set; }
	}

	[XmlRoot(ElementName = "EditTashilatNewAsliResult", Namespace = "http://tempuri.org/")]
	public class EditTashilatNewAsliResult
	{
		[XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public Errors Errors { get; set; }
		[XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string HasError { get; set; }
		[XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string ReturnValue { get; set; }		
	}

	[XmlRoot(ElementName = "EditTashilatNewAsliResponse", Namespace = "http://tempuri.org/")]
	public class EditTashilatNewAsliResponse
	{
		[XmlElement(ElementName = "EditTashilatNewAsliResult", Namespace = "http://tempuri.org/")]
		public EditTashilatNewAsliResult EditTashilatNewAsliResult { get; set; }		
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "EditTashilatNewAsliResponse", Namespace = "http://tempuri.org/")]
		public EditTashilatNewAsliResponse EditTashilatNewAsliResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Response
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }		
	}
}
