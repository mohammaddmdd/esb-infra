using System;
using System.Xml.Serialization;

namespace Mediator.GetPersonInfo
{
    // NOTE: Generated code may require at least .NET Framework 4.5 or .NET Core/Standard 2.0.
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
    public partial class Envelope
    {
        public EnvelopeBody Body { get; set; }
    }

    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public partial class EnvelopeBody
    {
        [System.Xml.Serialization.XmlElementAttribute(Namespace = "https://branch.ebanksepah.ir/")]
        public GetPersonInfoResponse GetPersonInfoResponse { get; set; }
    }

    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "https://branch.ebanksepah.ir/")]
    [System.Xml.Serialization.XmlRootAttribute(Namespace = "https://branch.ebanksepah.ir/", IsNullable = false)]
    public partial class GetPersonInfoResponse
    {
        public GetPersonInfoResponseGetPersonInfoResult GetPersonInfoResult { get; set; }
    }

    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "https://branch.ebanksepah.ir/")]
    public partial class GetPersonInfoResponseGetPersonInfoResult
    {
        public GetPersonInfoResponseGetPersonInfoResultErrorMessage ErrorMessage { get; set; }
        public GetPersonInfoResponseGetPersonInfoResultResult Result { get; set; }
    }

    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "https://branch.ebanksepah.ir/")]
    public partial class GetPersonInfoResponseGetPersonInfoResultErrorMessage
    {
        public long ErrorCode { get; set; }
        [System.Xml.Serialization.XmlArrayItemAttribute(IsNullable = false)]
        public string[] ErrorList { get; set; }
    }

    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "https://branch.ebanksepah.ir/")]
    public partial class GetPersonInfoResponseGetPersonInfoResultErrorMessageErrorList
    {
        public string @string { get; set; }
    }

    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "https://branch.ebanksepah.ir/")]
    public partial class GetPersonInfoResponseGetPersonInfoResultResult
    {
        public uint? ID { get; set; }
        public ulong? NationalCode { get; set; }
        public long? DateLastInquiry { get; set; }
        public long? BirthDate { get; set; }
        public long? BookNo { get; set; }
        public long? BookRow { get; set; }
        public long? DeathStatus { get; set; }
        public string DeathDate { get; set; }
        public string Family { get; set; }
        public string FatherName { get; set; }
        public long? Gender { get; set; }
        public string Name { get; set; }
        public long? OfficeCode { get; set; }
        public string OfficeName { get; set; }
        public string ShenasnameNo { get; set; }
        public string ShenasnameSeri { get; set; }
        public string ShenasnameSerial { get; set; }
        public string Zipcode { get; set; }
        public string ZipcodeDesc { get; set; }
        public long? ErrorCode { get; set; }
        public string ErrorString { get; set; }
        public bool? IsOnline { get; set; }
        public string exeptionMessage { get; set; }
        public string[] message { get; set; }
    }

    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    //[System.Xml.Serialization.XmlTypeAttribute(AnonymousType = true, Namespace = "https://branch.ebanksepah.ir/")]
    [XmlType(AnonymousType = true, Namespace = "https://branch.ebanksepah.ir/")]
    public partial class Message
    {
        public string @string { get; set; }
    }
}
