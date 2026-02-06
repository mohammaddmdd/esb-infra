using System.Xml.Serialization;

namespace Mediator.SabteAsnad.InquirySpecialByNationalCode.Models
{
    [XmlRoot(ElementName = "InquirySpecialByNationalCodeResult", Namespace = "http://tempuri.org/")]
    public class InquirySpecialByNationalCodeResult
    {
        [XmlElement(ElementName = "Address", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string Address { get; set; }
        [XmlElement(ElementName = "BankRuptcyDate", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string BankRuptcyDate { get; set; }
        [XmlElement(ElementName = "BranchList", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string BranchList { get; set; }
        [XmlElement(ElementName = "BreakUpDate", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string BreakUpDate { get; set; }
        [XmlElement(ElementName = "EstablishmentDate", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string EstablishmentDate { get; set; }
        [XmlElement(ElementName = "FollowUpNo", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string FollowUpNo { get; set; }
        [XmlElement(ElementName = "IsBankRupt", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string IsBankRupt { get; set; }
        [XmlElement(ElementName = "IsBranch", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string IsBranch { get; set; }
        [XmlElement(ElementName = "IsBreakUp", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string IsBreakUp { get; set; }
        [XmlElement(ElementName = "IsSettle", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string IsSettle { get; set; }
        [XmlElement(ElementName = "IsSuspention", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string IsSuspention { get; set; }
        [XmlElement(ElementName = "IsTaxRestricted", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string IsTaxRestricted { get; set; }
        [XmlElement(ElementName = "JSONRseult", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string JSONRseult { get; set; }
        [XmlElement(ElementName = "LastChangeDate", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string LastChangeDate { get; set; }
        [XmlElement(ElementName = "LegalPersonType", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string LegalPersonType { get; set; }
        [XmlElement(ElementName = "LegalPersonTypeId", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string LegalPersonTypeId { get; set; }
        [XmlElement(ElementName = "LicenseDate", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string LicenseDate { get; set; }
        [XmlElement(ElementName = "LicenseNumber", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string LicenseNumber { get; set; }
        [XmlElement(ElementName = "Message", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string Message { get; set; }
        [XmlElement(ElementName = "Name", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string Name { get; set; }
        [XmlElement(ElementName = "NationalCode", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "ParentLegalPerson", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string ParentLegalPerson { get; set; }
        [XmlElement(ElementName = "PostCode", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string PostCode { get; set; }
        [XmlElement(ElementName = "RegisterDate", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string RegisterDate { get; set; }
        [XmlElement(ElementName = "RegisterNumber", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string RegisterNumber { get; set; }
        [XmlElement(ElementName = "RegisterUnit", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string RegisterUnit { get; set; }
        [XmlElement(ElementName = "Residency", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string Residency { get; set; }
        [XmlElement(ElementName = "ReviewTypeID", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string ReviewTypeID { get; set; }
        [XmlElement(ElementName = "ReviewTypeState", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string ReviewTypeState { get; set; }
        [XmlElement(ElementName = "ReviewTypeTitle", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string ReviewTypeTitle { get; set; }
        [XmlElement(ElementName = "SettleDate", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string SettleDate { get; set; }
        [XmlElement(ElementName = "State", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string State { get; set; }
        [XmlElement(ElementName = "Successful", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string Successful { get; set; }
        [XmlElement(ElementName = "TaxRestrictDate", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string TaxRestrictDate { get; set; }
        [XmlElement(ElementName = "UnitId", Namespace = "http://schemas.datacontract.org/2004/07/ilenc.NationalCodeWCF.LegalPersonService")]
        public string UnitId { get; set; }
    }

    [XmlRoot(ElementName = "InquirySpecialByNationalCodeResponse", Namespace = "http://tempuri.org/")]
    public class InquirySpecialByNationalCodeResponse
    {
        [XmlElement(ElementName = "InquirySpecialByNationalCodeResult", Namespace = "http://tempuri.org/")]
        public InquirySpecialByNationalCodeResult InquirySpecialByNationalCodeResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "InquirySpecialByNationalCodeResponse", Namespace = "http://tempuri.org/")]
        public InquirySpecialByNationalCodeResponse InquirySpecialByNationalCodeResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}
