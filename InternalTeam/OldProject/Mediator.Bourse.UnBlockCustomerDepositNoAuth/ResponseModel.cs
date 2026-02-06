using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Bourse.UnBlockCustomerDepositNoAuth
{
    [XmlRoot(ElementName = "UnblockCustomerDepositWithoutAuthenticationResponse", Namespace = "http://tempuri.org/")]
    public class UnBlockCustomerResponse
    {
        [XmlElement(ElementName = "UnblockCustomerDepositWithoutAuthenticationResult", Namespace = "http://tempuri.org/")]
        public string Result { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "UnblockCustomerDepositWithoutAuthenticationResponse", Namespace = "http://tempuri.org/")]
        public UnBlockCustomerResponse Response { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }

    public class Response
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public string Data { get; set; }
        public int MessageCode { get; set; }
    }
}
