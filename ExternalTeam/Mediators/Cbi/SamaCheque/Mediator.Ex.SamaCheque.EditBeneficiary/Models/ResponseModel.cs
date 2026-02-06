using System;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.EditBeneficiary.Models
{
	[XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
	public class Error
	{
		[XmlElement(ElementName = "ErrorCode", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string ErrorCode { get; set; }
		[XmlElement(ElementName = "Field", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string Field { get; set; }
	}

	[XmlRoot(ElementName = "ErrorList", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
	public class ErrorList
	{
		[XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public List<Error> Errors { get; set; }
	}

	[XmlRoot(ElementName = "EditBeneficiaryResult", Namespace = "http://tempuri.org/")]
	public class EditBeneficiaryResult
	{
		[XmlElement(ElementName = "ErrorList", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public ErrorList ErrorList { get; set; }
		[XmlElement(ElementName = "IsValid", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public bool IsValid { get; set; }
		[XmlElement(ElementName = "RequestDateTime", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public DateTime RequestDateTime { get; set; }
		[XmlElement(ElementName = "RequestInfo", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public string RequestInfo { get; set; }
		[XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Cbi.Cheque.Models")]
		public bool ReturnValue { get; set; }
    }

	[XmlRoot(ElementName = "EditBeneficiaryResponse", Namespace = "http://tempuri.org/")]
	public class EditBeneficiaryResponse
	{
		[XmlElement(ElementName = "EditBeneficiaryResult", Namespace = "http://tempuri.org/")]
		public EditBeneficiaryResult EditBeneficiaryResult { get; set; }
    }

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "EditBeneficiaryResponse", Namespace = "http://tempuri.org/")]
		public EditBeneficiaryResponse EditBeneficiaryResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Response
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }
    }
}
