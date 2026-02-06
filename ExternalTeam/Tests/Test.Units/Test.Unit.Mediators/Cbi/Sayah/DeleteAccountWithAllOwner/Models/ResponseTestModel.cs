using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Cbi.Sayah.DeleteAccountWithAllOwner.Models
{
    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
	public class Error
	{
		[XmlElement(ElementName = "ErrorCd", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
		public string ErrorCd { get; set; }
		[XmlElement(ElementName = "ErrorDsc", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
		public string ErrorDsc { get; set; }
	}

	[XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
	public class Errors
	{
		[XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
		public List<Error> Error { get; set; }
	}

	[XmlRoot(ElementName = "DeleteAccountWithAllOwnerResult", Namespace = "http://tempuri.org/")]
	public class DeleteAccountWithAllOwnerResult
	{
		[XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
		public Errors Errors { get; set; }
		[XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
		public bool HasError { get; set; }
		[XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
		public bool ReturnValue { get; set; }
	}

	[XmlRoot(ElementName = "DeleteAccountWithAllOwnerResponse", Namespace = "http://tempuri.org/")]
	public class DeleteAccountWithAllOwnerResponse
	{
		[XmlElement(ElementName = "DeleteAccountWithAllOwnerResult", Namespace = "http://tempuri.org/")]
		public DeleteAccountWithAllOwnerResult DeleteAccountWithAllOwnerResult { get; set; }
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "DeleteAccountWithAllOwnerResponse", Namespace = "http://tempuri.org/")]
		public DeleteAccountWithAllOwnerResponse DeleteAccountWithAllOwnerResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class ResponseTest
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }
	}
}
