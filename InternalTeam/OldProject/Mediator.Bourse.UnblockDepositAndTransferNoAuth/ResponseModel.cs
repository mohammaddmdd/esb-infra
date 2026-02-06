using System;
using System.Xml.Serialization;

namespace Mediator.Bourse.UnblockDepositAndTransferNoAuth
{
    [XmlRoot(ElementName = "UnblockDepositAndTransferWithoutAuthenticationResponse", Namespace = "http://tempuri.org/")]
    public class UnBlockCustomerResponse
    {
        [XmlElement(ElementName = "UnblockDepositAndTransferWithoutAuthenticationResult", Namespace = "http://tempuri.org/")]
        public string Result { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "UnblockDepositAndTransferWithoutAuthenticationResponse", Namespace = "http://tempuri.org/")]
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
