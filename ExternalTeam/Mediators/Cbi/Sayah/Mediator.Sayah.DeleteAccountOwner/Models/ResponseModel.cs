using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Sayah.DeleteAccountOwner.Models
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

    [XmlRoot(ElementName = "DeleteAccountOwnerResult", Namespace = "http://tempuri.org/")]
    public class DeleteAccountOwnerResult
    {
        [XmlElement(ElementName = "Errors", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public Errors Errors { get; set; }
        [XmlElement(ElementName = "HasError", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public bool HasError { get; set; }
        [XmlElement(ElementName = "ReturnValue", Namespace = "http://schemas.datacontract.org/2004/07/Sayah.DataContract")]
        public bool ReturnValue { get; set; }
        [XmlAttribute(AttributeName = "a", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string A { get; set; }
        [XmlAttribute(AttributeName = "i", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string I { get; set; }
    }

    [XmlRoot(ElementName = "DeleteAccountOwnerResponse", Namespace = "http://tempuri.org/")]
    public class DeleteAccountOwnerResponse
    {
        [XmlElement(ElementName = "DeleteAccountOwnerResult", Namespace = "http://tempuri.org/")]
        public DeleteAccountOwnerResult DeleteAccountOwnerResult { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "DeleteAccountOwnerResponse", Namespace = "http://tempuri.org/")]
        public DeleteAccountOwnerResponse DeleteAccountOwnerResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "s", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string S { get; set; }
    }
}
