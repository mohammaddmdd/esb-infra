using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.CbiRest.GetBankBajeList
{
    [XmlRoot(ElementName = "BajeInfo", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
    public class BajeInfo
    {
        [XmlElement(ElementName = "Address", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string Address { get; set; }
        [XmlElement(ElementName = "BajeCode", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string BajeCode { get; set; }
        [XmlElement(ElementName = "BajeName", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string BajeName { get; set; }
        [XmlElement(ElementName = "CityName", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string CityName { get; set; }
        [XmlElement(ElementName = "FaxNumber", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string FaxNumber { get; set; }
        [XmlElement(ElementName = "LastModifyDate", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string LastModifyDate { get; set; }
        [XmlElement(ElementName = "LicenseDate", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string LicenseDate { get; set; }
        [XmlElement(ElementName = "LicenseNumber", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string LicenseNumber { get; set; }
        [XmlElement(ElementName = "OpenDate", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string OpenDate { get; set; }
        [XmlElement(ElementName = "PhoneNumber", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string PhoneNumber { get; set; }
        [XmlElement(ElementName = "Region", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string Region { get; set; }
        [XmlElement(ElementName = "ShobeNazerCode", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ShobeNazerCode { get; set; }
        [XmlElement(ElementName = "ShobeNazerName", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ShobeNazerName { get; set; }
        [XmlElement(ElementName = "StateName", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string StateName { get; set; }
        [XmlElement(ElementName = "Status", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string Status { get; set; }
        [XmlElement(ElementName = "StatusDescription", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string StatusDescription { get; set; }
        [XmlElement(ElementName = "ZipCode", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ZipCode { get; set; }
    }

    [XmlRoot(ElementName = "GetBankBajeListResult", Namespace = "http://tempuri.org/")]
    public class GetBankBajeListResult
    {
        [XmlElement(ElementName = "BajeInfo", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public List<BajeInfo> BajeInfo { get; set; }
    }

    [XmlRoot(ElementName = "GetBankBajeListResponse", Namespace = "http://tempuri.org/")]
    public class GetBankBajeListResponse
    {
        [XmlElement(ElementName = "GetBankBajeListResult", Namespace = "http://tempuri.org/")]
        public GetBankBajeListResult GetBankBajeListResult { get; set; }
       
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetBankBajeListResponse", Namespace = "http://tempuri.org/")]
        public GetBankBajeListResponse GetBankBajeListResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}
