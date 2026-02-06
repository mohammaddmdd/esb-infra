using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Core.MatchingShebawithNationalCode
{
	[XmlRoot(ElementName = "Message02", Namespace = "https://ibank.bankpasargad.com")]
	public class Message02
	{
		[XmlElement(ElementName = "ApplicantBicCode", Namespace = "https://ibank.bankpasargad.com")]
		public string ApplicantBicCode { get; set; }
		[XmlElement(ElementName = "IBAN", Namespace = "https://ibank.bankpasargad.com")]
		public string IBAN { get; set; }
		[XmlElement(ElementName = "PaymentCode", Namespace = "https://ibank.bankpasargad.com")]
		public string PaymentCode { get; set; }
		[XmlElement(ElementName = "RefrenceNumber", Namespace = "https://ibank.bankpasargad.com")]
		public string RefrenceNumber { get; set; }
		[XmlElement(ElementName = "AccountType", Namespace = "https://ibank.bankpasargad.com")]
		public string AccountType { get; set; }
		[XmlElement(ElementName = "CodeType", Namespace = "https://ibank.bankpasargad.com")]
		public string CodeType { get; set; }
		[XmlArray(ElementName = "InquiryList", Namespace = "https://ibank.bankpasargad.com")]
		[XmlArrayItem("InquiryCode")]
		public List<string> InquiryList { get; set; }		
	}

	[XmlRoot(ElementName = "DepositIbanInquiryReceive", Namespace = "https://ibank.bankpasargad.com")]
	public class DepositIbanInquiryReceive
	{
		[XmlElement(ElementName = "message02", Namespace = "https://ibank.bankpasargad.com")]
		public Message02 Message02 { get; set; }
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "DepositIbanInquiryReceive", Namespace = "https://ibank.bankpasargad.com")]
		public DepositIbanInquiryReceive DepositIbanInquiryReceive { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Envelope
	{
		[XmlElement(ElementName = "Header", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public string Header { get; set; }
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }
		[XmlAttribute(AttributeName = "soapenv", Namespace = "http://www.w3.org/2000/xmlns/")]
		public string Soapenv { get; set; }
		[XmlAttribute(AttributeName = "iban", Namespace = "http://www.w3.org/2000/xmlns/")]
		public string Iban { get; set; }
	}
}
