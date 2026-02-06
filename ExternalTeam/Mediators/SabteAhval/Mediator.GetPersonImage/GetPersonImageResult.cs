namespace Mediator.GetPersonImage
{

    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    [System.Xml.Serialization.XmlRoot(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
    public partial class Envelope
    {
        public EnvelopeBody Body { get; set; }
    }

    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public partial class EnvelopeBody
    {
        [System.Xml.Serialization.XmlElement(Namespace = "https://branch.ebanksepah.ir/")]
        public GetPersonImageResponse GetPersonImageResponse { get; set; }
    }

    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "https://branch.ebanksepah.ir/")]
    [System.Xml.Serialization.XmlRoot(Namespace = "https://branch.ebanksepah.ir/", IsNullable = false)]
    public partial class GetPersonImageResponse
    {
        public GetPersonImageResponseGetPersonImageResult GetPersonImageResult { get; set; }
    }

    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "https://branch.ebanksepah.ir/")]
    public partial class GetPersonImageResponseGetPersonImageResult
    {
        public GetPersonImageResponseGetPersonImageResultErrorMessage ErrorMessage { get; set; }
        public GetPersonImageResponseGetPersonImageResultResult Result { get; set; }
    }

    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "https://branch.ebanksepah.ir/")]
    public partial class GetPersonImageResponseGetPersonImageResultErrorMessage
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

    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [System.Xml.Serialization.XmlType(AnonymousType = true, Namespace = "https://branch.ebanksepah.ir/")]
    public partial class GetPersonImageResponseGetPersonImageResultResult
    {
        public long? ID { get; set; }
        public long? NationalCode { get; set; }
        public string SerialNumber { get; set; }
        public long? DateLastInquiry { get; set; }
        public string Image { get; set; }
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public object BirthDate { get; set; }
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public object BookNo { get; set; }
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public object BookRow { get; set; }
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public object DeathStatus { get; set; }
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public object Gender { get; set; }
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public object OfficeCode { get; set; }
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public object ShenasnameNo { get; set; }
        [System.Xml.Serialization.XmlElement(IsNullable = true)]
        public object ShenasnameSerial { get; set; }
        public long ErrorCode { get; set; }
        public string ErrorString { get; set; }
        public bool IsOnline { get; set; }
        public string ByteImage { get; set; }
        public string[] message { get; set; }
    }
}
