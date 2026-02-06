using System.Collections.Generic;
using System.Xml.Serialization;
using Mediator.Ex.Samat.EditTashilatNewTakmili.Models.SubModels;

namespace Mediator.Ex.Samat.EditTashilatNewTakmili.Models
{    
	[XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
	public class Errors
	{
		[XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public List<ErrorResponse> Error { get; set; }
	}

	[XmlRoot(ElementName = "EditTashilatNewTakmiliResult", Namespace = "http://tempuri.org/")]
	public class EditTashilatNewTakmiliResult
	{
		[XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public Errors Errors { get; set; }
		[XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string HasError { get; set; }
		[XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public string ReturnValue { get; set; }		
	}

	[XmlRoot(ElementName = "EditTashilatNewTakmiliResponse", Namespace = "http://tempuri.org/")]
	public class EditTashilatNewTakmiliResponse
	{
		[XmlElement(ElementName = "EditTashilatNewTakmiliResult", Namespace = "http://tempuri.org/")]
		public EditTashilatNewTakmiliResult EditTashilatNewTakmiliResult { get; set; }		
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "EditTashilatNewTakmiliResponse", Namespace = "http://tempuri.org/")]
		public EditTashilatNewTakmiliResponse EditTashilatNewTakmiliResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Response
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }		
	}
}
