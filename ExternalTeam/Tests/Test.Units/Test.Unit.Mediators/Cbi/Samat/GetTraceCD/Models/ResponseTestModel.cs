using System.Collections.Generic;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Cbi.Samat.GetTraceCD.Models
{
    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class Error
    {
        [XmlElement(ElementName = "ErrorCd", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ErrorCd { get; set; }
        [XmlElement(ElementName = "ErrorDsc", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ErrorDsc { get; set; }
    }

    [XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
    public class Errors
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public List<Error> Error { get; set; }
    }

    [XmlRoot(ElementName = "GetTraceCDResult", Namespace = "http://tempuri.org/")]
    public class GetTraceCDResult
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public Errors Errors { get; set; }
        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public bool? HasError { get; set; }
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ReturnValue { get; set; }
    }

    [XmlRoot(ElementName = "GetTraceCDResponse", Namespace = "http://tempuri.org/")]
    public class GetTraceCDResponse
    {
        [XmlElement(ElementName = "GetTraceCDResult", Namespace = "http://tempuri.org/")]
        public GetTraceCDResult GetTraceCDResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class OldBody
    {
        [XmlElement(ElementName = "GetTraceCDResponse", Namespace = "http://tempuri.org/")]
        public GetTraceCDResponse GetTraceCDResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class OldEnvelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public OldBody Body { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class NewEnvelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public NewBody Body { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class NewBody
    {
        [XmlElement(ElementName = "GetTashilat_TraceCDResponse", Namespace = "http://tempuri.org/")]
        public GetTashilat_TraceCDResponse GetTashilat_TraceCDResponse { get; set; }
    }

    [XmlRoot(ElementName = "GetTashilat_TraceCDResponse", Namespace = "http://tempuri.org/")]
    public class GetTashilat_TraceCDResponse
    {
        [XmlElement(ElementName = "GetTashilat_TraceCDResult", Namespace = "http://tempuri.org/")]
        public GetTashilat_TraceCDResult GetTashilat_TraceCDResult { get; set; }
    }

    [XmlRoot(ElementName = "GetTashilat_TraceCDResult", Namespace = "http://tempuri.org/")]
    public class GetTashilat_TraceCDResult
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public Errors Errors { get; set; }
        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public bool? HasError { get; set; }
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Samat.Base.DataContract")]
        public string ReturnValue { get; set; }
    }
}
