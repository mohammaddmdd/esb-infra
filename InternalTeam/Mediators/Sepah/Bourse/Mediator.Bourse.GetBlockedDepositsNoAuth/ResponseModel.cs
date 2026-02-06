using System;
using System.Collections.Generic;
using System.Xml.Serialization;
namespace Mediator.Bourse.GetBlockedDepositsNoAuth
{

    [XmlRoot(ElementName = "GetBlockedDepositsWithoutAuthenticationResult", Namespace = "http://tempuri.org/")]
    public class GetBlockedDeposits
    {
        [XmlElement(ElementName = "GetBlockedDepositsWithoutAuthenticationResult", Namespace = "http://tempuri.org/")]
        public string Result { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetBlockedDepositsWithoutAuthenticationResponse", Namespace = "http://tempuri.org/")]
        public GetBlockedDeposits Response { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }

    public class Datum
    {
        public string BlockNumber { get; set; }
        public string BlockingTime { get; set; }
        public string BlockedDeposit { get; set; }
        public string BlockedAmount { get; set; }
    }

    public class Response
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<Datum> Data { get; set; }
        public int MessageCode { get; set; }
    }
}
