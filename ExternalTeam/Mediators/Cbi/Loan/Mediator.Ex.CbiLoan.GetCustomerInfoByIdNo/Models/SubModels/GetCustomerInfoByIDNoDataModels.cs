using System.Xml.Serialization;

namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIdNo.Models.SubModels
{
    [XmlRoot(ElementName = "GetCustomerInfoByIDNoResult", Namespace = "http://tempuri.org/")]
    public class GetCustomerInfoByIDNoData
    {
        [XmlElement(ElementName = "Amount", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public long? Amount { get; set; }

        [XmlElement(ElementName = "BnkCD", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string BnkCD { get; set; }

        [XmlElement(ElementName = "BnkName", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string BnkName { get; set; }

        [XmlElement(ElementName = "BrDT", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string BrDT { get; set; }

        [XmlElement(ElementName = "BrLoc", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string BrLoc { get; set; }

        [XmlElement(ElementName = "BrNo", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string BrNo { get; set; }

        [XmlElement(ElementName = "CityCD", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string CityCD { get; set; }

        [XmlElement(ElementName = "CityName", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string CityName { get; set; }

        [XmlElement(ElementName = "CstmrID", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public long? CstmrID { get; set; }

        [XmlElement(ElementName = "Description", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string Description { get; set; }

        [XmlElement(ElementName = "ErrorMsg", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string ErrorMsg { get; set; }

        [XmlElement(ElementName = "FName", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string FName { get; set; }

        [XmlElement(ElementName = "Father", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string Father { get; set; }

        [XmlElement(ElementName = "GhrDT", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string GhrDT { get; set; }

        [XmlElement(ElementName = "IDNo", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string IDNo { get; set; }

        [XmlElement(ElementName = "IDNo2", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string IDNo2 { get; set; }

        [XmlElement(ElementName = "IsarST", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public long? IsarST { get; set; }

        [XmlElement(ElementName = "IsarSTEstlmTime", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string IsarSTEstlmTime { get; set; }

        [XmlElement(ElementName = "IsarSTResult", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string IsarSTResult { get; set; }

        [XmlElement(ElementName = "IsarSTResultCode", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string IsarSTResultCode { get; set; }

        [XmlElement(ElementName = "LName", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string LName { get; set; }

        [XmlElement(ElementName = "MarrDT", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string MarrDT { get; set; }

        [XmlElement(ElementName = "MobileNo", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string MobileNo { get; set; }

        [XmlElement(ElementName = "ModifyDT", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string ModifyDT { get; set; }

        [XmlElement(ElementName = "RegionCD", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string RegionCD { get; set; }

        [XmlElement(ElementName = "Rejects", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string Rejects { get; set; }

        [XmlElement(ElementName = "Sex", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public long? Sex { get; set; }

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
        public long? Status { get; set; }

        [XmlElement(ElementName = "SuggShb", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string SuggShb { get; set; }

        [XmlElement(ElementName = "Teh_ST", Namespace = "http://schemas.datacontract.org/2004/07/VEServices")]
        public string Teh_ST { get; set; }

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
}
