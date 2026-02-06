using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Ex.Sayah.CustomerHasCommonShebaId.Models
{
    [XmlRoot(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
    public class Error
    {
        [XmlElement(ElementName = "ErrorCd", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string ErrorCd { get; set; }

        [XmlElement(ElementName = "ErrorDsc", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public string ErrorDsc { get; set; }
    }

    [XmlRoot(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
    public class Errors
    {
        [XmlElement(ElementName = "Error", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public List<Error> Error { get; set; }
    }

    [XmlRoot(ElementName = "CustomerHasCommonShebaIdResult", Namespace = "http://tempuri.org/")]
    public class CustomerHasCommonShebaIdResult
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public Errors Errors { get; set; }

        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public bool HasError { get; set; }

        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public bool ReturnValue { get; set; }       
    }

    [XmlRoot(ElementName = "CustomerHasCommonShebaIdResponse", Namespace = "http://tempuri.org/")]
    public class CustomerHasCommonShebaIdResponse
    {
        [XmlElement(ElementName = "CustomerHasCommonShebaIdResult", Namespace = "http://tempuri.org/")]
        public CustomerHasCommonShebaIdResult CustomerHasCommonShebaIdResult { get; set; }        
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "CustomerHasCommonShebaIdResponse", Namespace = "http://tempuri.org/")]
        public CustomerHasCommonShebaIdResponse CustomerHasCommonShebaIdResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }        
    }
}
