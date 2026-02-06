using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Bourse.GetBlockingDetailsNoAuth
{
    [XmlRoot(ElementName = "GetBlockingDetailsWithoutAuthenticationResponse", Namespace = "http://tempuri.org/")]
    public class UnBlockCustomerResponse
    {
        [XmlElement(ElementName = "GetBlockingDetailsWithoutAuthenticationResult", Namespace = "http://tempuri.org/")]
        public string Result { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetBlockingDetailsWithoutAuthenticationResponse", Namespace = "http://tempuri.org/")]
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
        public DataResponse Data { get; set; }
        public int MessageCode { get; set; }
    }
    public class DataResponse
    {
        public string BlockNumber { get; set; }
        public string BlockingTime { get; set; }
        public string BlockedDeposit { get; set; }
        public string BlockedAmount { get; set; }
        public List<Unblocking> Unblockings { get; set; }
        public List<object> Transfers { get; set; }
        public List<object> IncreaseBlocks { get; set; }
    }

    public class Unblocking
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
