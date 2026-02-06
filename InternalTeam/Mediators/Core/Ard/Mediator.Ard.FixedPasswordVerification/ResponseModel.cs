using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Ard.FixedPasswordVerification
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
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "AuthenticateByDepositNumberResponse", Namespace = "http://baker.org/")]
        public AuthenticateByDepositNumberResponse AuthenticateByDepositNumberResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }

    }
}
