using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Ex.Samat.SendOrginalAmountForTashilat.Models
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

	[XmlRoot(ElementName = "SendOrginalAmountForTashilatResult", Namespace = "http://tempuri.org/")]
	public class SendOrginalAmountForTashilatResult
	{
		[XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public Errors Errors { get; set; }
		[XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public bool? HasError { get; set; }
		[XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
		public bool? ReturnValue { get; set; }
	}

	[XmlRoot(ElementName = "SendOrginalAmountForTashilatResponse", Namespace = "http://tempuri.org/")]
	public class SendOrginalAmountForTashilatResponse
	{
		[XmlElement(ElementName = "SendOrginalAmountForTashilatResult", Namespace = "http://tempuri.org/")]
		public SendOrginalAmountForTashilatResult SendOrginalAmountForTashilatResult { get; set; }
		[XmlAttribute(AttributeName = "xmlns")]
		public string Xmlns { get; set; }
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "SendOrginalAmountForTashilatResponse", Namespace = "http://tempuri.org/")]
		public SendOrginalAmountForTashilatResponse SendOrginalAmountForTashilatResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Response
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }
	}
}
