using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.CbiRest.GetBankShoabList.Models
{
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
    
    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetBankShoabListResponse", Namespace = "http://tempuri.org/")]
        public GetBankShoabListResponse GetBankShoabListResponse { get; set; }

        [XmlElement(ElementName = "Fault", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Fault Fault { get; set; }
    }

    #region ShoabInfo

    [XmlRoot(ElementName = "ShoabInfo", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
    public class ShoabInfo
    {
        [XmlElement(ElementName = "ActivityType", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ActivityType { get; set; }
        [XmlElement(ElementName = "ActivityTypeName", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ActivityTypeName { get; set; }
        [XmlElement(ElementName = "Address", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string Address { get; set; }
        [XmlElement(ElementName = "CityCD", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string CityCD { get; set; }
        [XmlElement(ElementName = "CityName", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string CityName { get; set; }
        [XmlElement(ElementName = "EStateST", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string EStateST { get; set; }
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
        [XmlElement(ElementName = "ShobeCode", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ShobeCode { get; set; }
        [XmlElement(ElementName = "ShobeEdghamiCode", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ShobeEdghamiCode { get; set; }
        [XmlElement(ElementName = "ShobeEdghamiSwiftCode", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ShobeEdghamiSwiftCode { get; set; }
        [XmlElement(ElementName = "ShobeName", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ShobeName { get; set; }
        [XmlElement(ElementName = "ShobeOldCode", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ShobeOldCode { get; set; }
        [XmlElement(ElementName = "ShobeSwiftCode", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ShobeSwiftCode { get; set; }
        [XmlElement(ElementName = "StateCD", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string StateCD { get; set; }
        [XmlElement(ElementName = "StateName", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string StateName { get; set; }
        [XmlElement(ElementName = "Status", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string Status { get; set; }
        [XmlElement(ElementName = "StatusDescription", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string StatusDescription { get; set; }
        [XmlElement(ElementName = "ZipCode", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public string ZipCode { get; set; }
    }

    [XmlRoot(ElementName = "GetBankShoabListResult", Namespace = "http://tempuri.org/")]
    public class GetBankShoabListResult
    {
        [XmlElement(ElementName = "ShoabInfo", Namespace = "http://schemas.datacontract.org/2004/07/BankUnitsService")]
        public List<ShoabInfo> ShoabInfo { get; set; }
    }

    [XmlRoot(ElementName = "GetBankShoabListResponse", Namespace = "http://tempuri.org/")]
    public class GetBankShoabListResponse
    {
        [XmlElement(ElementName = "GetBankShoabListResult", Namespace = "http://tempuri.org/")]
        public GetBankShoabListResult GetBankShoabListResult { get; set; }
    }

    #endregion

    [XmlRoot(ElementName = "faultcode")]
    public class Faultcode
    {
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "faultstring")]
    public class Faultstring
    {
        [XmlText]
        public string Text { get; set; }
    }

    [XmlRoot(ElementName = "ExceptionDetail", Namespace = "http://schemas.datacontract.org/2004/07/System.ServiceModel")]
    public class ExceptionDetail
    {
        [XmlElement(ElementName = "Message", Namespace = "http://schemas.datacontract.org/2004/07/System.ServiceModel")]
        public string Message { get; set; }
        [XmlElement(ElementName = "StackTrace", Namespace = "http://schemas.datacontract.org/2004/07/System.ServiceModel")]
        public string StackTrace { get; set; }
        [XmlElement(ElementName = "Type", Namespace = "http://schemas.datacontract.org/2004/07/System.ServiceModel")]
        public string Type { get; set; }
    }

    [XmlRoot(ElementName = "detail")]
    public class Detail
    {
        [XmlElement(ElementName = "ExceptionDetail", Namespace = "http://schemas.datacontract.org/2004/07/System.ServiceModel")]
        public ExceptionDetail ExceptionDetail { get; set; }
    }

    [XmlRoot(ElementName = "Fault", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Fault
    {
        [XmlElement(ElementName = "faultcode")]
        public Faultcode Faultcode { get; set; }
        [XmlElement(ElementName = "faultstring")]
        public Faultstring Faultstring { get; set; }
        [XmlElement(ElementName = "detail")]
        public Detail Detail { get; set; }
    }
}
