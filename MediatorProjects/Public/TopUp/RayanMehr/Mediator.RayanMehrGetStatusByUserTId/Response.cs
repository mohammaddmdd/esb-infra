using System.Xml.Serialization;

namespace Mediator.RayanMehrGetStatusByUserTId
{
	[XmlRoot(ElementName = "GetStatusByOptionalMerchantDataResult", Namespace = "http://tempuri.org/")]
	public class GetStatusByOptionalMerchantDataResult
	{
		[XmlElement(ElementName = "OperationTransactionId", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string OperationTransactionId { get; set; }
		[XmlElement(ElementName = "ResultCode", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string ResultCode { get; set; }
		[XmlElement(ElementName = "StatusCode", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string StatusCode { get; set; }
		[XmlElement(ElementName = "TransactionId", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string TransactionId { get; set; }
		[XmlElement(ElementName = "TransactionResultCode", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string TransactionResultCode { get; set; }
		[XmlElement(ElementName = "TransactionStatusCode", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string TransactionStatusCode { get; set; }
		[XmlAttribute(AttributeName = "a", Namespace = "http://www.w3.org/2000/xmlns/")]
		public string A { get; set; }
		[XmlAttribute(AttributeName = "i", Namespace = "http://www.w3.org/2000/xmlns/")]
		public string I { get; set; }
	}

	[XmlRoot(ElementName = "GetStatusByOptionalMerchantDataResponse", Namespace = "http://tempuri.org/")]
	public class GetStatusByOptionalMerchantDataResponse
	{
		[XmlElement(ElementName = "GetStatusByOptionalMerchantDataResult", Namespace = "http://tempuri.org/")]
		public GetStatusByOptionalMerchantDataResult GetStatusByOptionalMerchantDataResult { get; set; }
		[XmlAttribute(AttributeName = "xmlns")]
		public string Xmlns { get; set; }
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "GetStatusByOptionalMerchantDataResponse", Namespace = "http://tempuri.org/")]
		public GetStatusByOptionalMerchantDataResponse GetStatusByOptionalMerchantDataResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Envelope
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }
		[XmlAttribute(AttributeName = "s", Namespace = "http://www.w3.org/2000/xmlns/")]
		public string S { get; set; }
	}
}
