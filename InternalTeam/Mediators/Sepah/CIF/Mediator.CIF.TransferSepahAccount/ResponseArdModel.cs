using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.CIF.TransferSepahAccount
{
    [XmlRoot(ElementName = "AuthenticateByDepositNumberResult", Namespace = "http://baker.org/")]
    public class AuthenticateByDepositNumberResult
    {
        [XmlElement(ElementName = "ResultCode", Namespace = "http://baker.org/")]
        public string ResultCode { get; set; }
        [XmlElement(ElementName = "Message", Namespace = "http://baker.org/")]
        public string Message { get; set; }
    }

    [XmlRoot(ElementName = "AuthenticateByDepositNumberResponse", Namespace = "http://baker.org/")]
    public class AuthenticateByDepositNumberResponse
    {
        [XmlElement(ElementName = "AuthenticateByDepositNumberResult", Namespace = "http://baker.org/")]
        public AuthenticateByDepositNumberResult AuthenticateByDepositNumberResult { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ArdBody
    {
        [XmlElement(ElementName = "AuthenticateByDepositNumberResponse", Namespace = "http://baker.org/")]
        public AuthenticateByDepositNumberResponse AuthenticateByDepositNumberResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ResponseArdModel
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public ArdBody Body { get; set; }
        [XmlAttribute(AttributeName = "soap", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Soap { get; set; }
        [XmlAttribute(AttributeName = "xsi", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Xsi { get; set; }
        [XmlAttribute(AttributeName = "xsd", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Xsd { get; set; }
    }
}
