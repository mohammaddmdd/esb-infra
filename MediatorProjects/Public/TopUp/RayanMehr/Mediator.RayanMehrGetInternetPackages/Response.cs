using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.RayanMehrGetInternetPackages
{

	[XmlRoot(ElementName = "BoltonV7", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
	public class BoltonV7
	{
		[XmlElement(ElementName = "DurationInHours", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string DurationInHours { get; set; }
		[XmlElement(ElementName = "Id", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string Id { get; set; }
		[XmlElement(ElementName = "IsActive", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string IsActive { get; set; }
		[XmlElement(ElementName = "IsObsolete", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string IsObsolete { get; set; }
		[XmlElement(ElementName = "Name", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string Name { get; set; }
		[XmlElement(ElementName = "Price", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string Price { get; set; }
		[XmlElement(ElementName = "OperatorId", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string OperatorId { get; set; }
		[XmlElement(ElementName = "SymTypeId", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public string SymTypeId { get; set; }
	}

	[XmlRoot(ElementName = "Boltons", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
	public class Boltons
	{
		[XmlElement(ElementName = "BoltonV7", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public List<BoltonV7> BoltonV7 { get; set; }
	}

	[XmlRoot(ElementName = "GetInternetPackagesResult", Namespace = "http://tempuri.org/")]
	public class GetInternetPackagesResult
	{
		[XmlElement(ElementName = "Boltons", Namespace = "http://schemas.datacontract.org/2004/07/Rayanmehr.eCharge.WebService.DataContracts.Strict.Version7")]
		public Boltons Boltons { get; set; }
		[XmlAttribute(AttributeName = "a", Namespace = "http://www.w3.org/2000/xmlns/")]
		public string A { get; set; }
		[XmlAttribute(AttributeName = "i", Namespace = "http://www.w3.org/2000/xmlns/")]
		public string I { get; set; }
	}

	[XmlRoot(ElementName = "GetInternetPackagesResponse", Namespace = "http://tempuri.org/")]
	public class GetInternetPackagesResponse
	{
		[XmlElement(ElementName = "GetInternetPackagesResult", Namespace = "http://tempuri.org/")]
		public GetInternetPackagesResult GetInternetPackagesResult { get; set; }
		[XmlAttribute(AttributeName = "xmlns")]
		public string Xmlns { get; set; }
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "GetInternetPackagesResponse", Namespace = "http://tempuri.org/")]
		public GetInternetPackagesResponse GetInternetPackagesResponse { get; set; }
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
