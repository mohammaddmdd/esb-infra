using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Sayah.ChangeAccount.Models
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

    [XmlRoot(ElementName = "ChangeAccountResult", Namespace = "http://tempuri.org/")]
    public class ChangeAccountResult
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public Errors Errors { get; set; }
        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public bool HasError { get; set; }
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public bool ReturnValue { get; set; }       
    }

    [XmlRoot(ElementName = "ChangeAccountResponse", Namespace = "http://tempuri.org/")]
    public class ChangeAccountResponse
    {
        [XmlElement(ElementName = "ChangeAccountResult", Namespace = "http://tempuri.org/")]
        public ChangeAccountResult ChangeAccountResult { get; set; }       
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "ChangeAccountResponse", Namespace = "http://tempuri.org/")]
        public ChangeAccountResponse ChangeAccountResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }        
    }
}
