using System.Xml.Serialization;

namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoVC.Models
{
    [XmlRoot(ElementName = "GetCustomerInfoByIDNoVCResult", Namespace = "http://tempuri.org/")]
	public class GetCustomerInfoByIDNoVCResult
	{
		[XmlElement(ElementName = "Amount", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public long? Amount { get; set; }
		[XmlElement(ElementName = "BnkCD", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string BnkCD { get; set; }
		[XmlElement(ElementName = "BnkName", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string BnkName { get; set; }
		[XmlElement(ElementName = "CBrDT", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CBrDT { get; set; }
		[XmlElement(ElementName = "CBrLoc", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CBrLoc { get; set; }
		[XmlElement(ElementName = "CBrLocFertRate", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public decimal? CBrLocFertRate { get; set; }
		[XmlElement(ElementName = "CBrNo", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CBrNo { get; set; }
		[XmlElement(ElementName = "CFName", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CFName { get; set; }
		[XmlElement(ElementName = "CGender", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CGender { get; set; }
		[XmlElement(ElementName = "CIDNo", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CIDNo { get; set; }
		[XmlElement(ElementName = "CLName", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CLName { get; set; }
		[XmlElement(ElementName = "CFather", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CFather { get; set; }
		[XmlElement(ElementName = "ChildNo", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public int? ChildNo { get; set; }
		[XmlElement(ElementName = "CityCD", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CityCD { get; set; }
		[XmlElement(ElementName = "CityName", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CityName { get; set; }
		[XmlElement(ElementName = "Description", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string Description { get; set; }
		[XmlElement(ElementName = "DocCompleteDT", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string DocCompleteDT { get; set; }
		[XmlElement(ElementName = "ErrorMsg", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string ErrorMsg { get; set; }
		[XmlElement(ElementName = "GhrDT", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string GhrDT { get; set; }
		[XmlElement(ElementName = "Hezanat", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public int? Hezanat { get; set; }
		[XmlElement(ElementName = "MobileNo", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string MobileNo { get; set; }
		[XmlElement(ElementName = "ModifyDT", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string ModifyDT { get; set; }
		[XmlElement(ElementName = "PBrDT", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string PBrDT { get; set; }
		[XmlElement(ElementName = "PBrLoc", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string PBrLoc { get; set; }
		[XmlElement(ElementName = "PBrLocFertRate", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public decimal? PBrLocFertRate { get; set; }
		[XmlElement(ElementName = "PBrNo", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string PBrNo { get; set; }
		[XmlElement(ElementName = "PFName", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string PFName { get; set; }
		[XmlElement(ElementName = "PFather", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string PFather { get; set; }
		[XmlElement(ElementName = "PIDNo", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string PIDNo { get; set; }
		[XmlElement(ElementName = "PLName", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string PLName { get; set; }
		[XmlElement(ElementName = "RegionCD", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string RegionCD { get; set; }
		[XmlElement(ElementName = "Rejects", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string Rejects { get; set; }
		[XmlElement(ElementName = "ReqID", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public long? ReqID { get; set; }
		[XmlElement(ElementName = "ShbCD", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string ShbCD { get; set; }
		[XmlElement(ElementName = "ShbDate", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string ShbDate { get; set; }
		[XmlElement(ElementName = "ShbReceptionDT", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string ShbReceptionDT { get; set; }
		[XmlElement(ElementName = "StateCD", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string StateCD { get; set; }
		[XmlElement(ElementName = "StateName", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string StateName { get; set; }
		[XmlElement(ElementName = "Status", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public int? Status { get; set; }
		[XmlElement(ElementName = "SuggShb", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string SuggShb { get; set; }
		[XmlElement(ElementName = "TelNo", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string TelNo { get; set; }
		[XmlElement(ElementName = "TraceCD", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string TraceCD { get; set; }
		[XmlElement(ElementName = "ZipCD", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string ZipCD { get; set; }
		[XmlElement(ElementName = "address", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string Address { get; set; }
		[XmlElement(ElementName = "cDate", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CDate { get; set; }
		[XmlElement(ElementName = "cTime", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
		public string CTime { get; set; }
	}

	[XmlRoot(ElementName = "GetCustomerInfoByIDNoVCResponse", Namespace = "http://tempuri.org/")]
	public class GetCustomerInfoByIDNoVCResponse
	{
		[XmlElement(ElementName = "GetCustomerInfoByIDNoVCResult", Namespace = "http://tempuri.org/")]
		public GetCustomerInfoByIDNoVCResult GetCustomerInfoByIDNoVCResult { get; set; }		
	}

	[XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Body
	{
		[XmlElement(ElementName = "GetCustomerInfoByIDNoVCResponse", Namespace = "http://tempuri.org/")]
		public GetCustomerInfoByIDNoVCResponse GetCustomerInfoByIDNoVCResponse { get; set; }
	}

	[XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
	public class Response
	{
		[XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
		public Body Body { get; set; }		
	}
}
