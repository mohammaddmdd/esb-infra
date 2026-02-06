using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.In.ModernBanking.InquiryBrokerDepositNumber.Models
{
    [XmlRoot(ElementName = "GetBrokerAssignmentWithoutAuthenticationResponse", Namespace = "http://tempuri.org/")]
    public class GetBrokerAssignmentWithoutAuthenticationResponse
    {
        [XmlElement(ElementName = "GetBrokerAssignmentWithoutAuthenticationResult", Namespace = "http://tempuri.org/")]
        public string GetBrokerAssignmentWithoutAuthenticationResult { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }
    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetBrokerAssignmentWithoutAuthenticationResponse", Namespace = "http://tempuri.org/")]
        public GetBrokerAssignmentWithoutAuthenticationResponse GetBrokerAssignmentWithoutAuthenticationResponse { get; set; }
    }
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "soap", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Soap { get; set; }
        [XmlAttribute(AttributeName = "xsi", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Xsi { get; set; }
        [XmlAttribute(AttributeName = "xsd", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Xsd { get; set; }
    }
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public Data Data { get; set; }
        public string MessageCode { get; set; }
        public string ErrorCode { get; set; }
    }

    public class Data
    {
        public string DepositNumber { get; set; }
        public int BrokerId { get; set; }
        public BrokerAssignmentState State { get; set; }
    }

    public enum BrokerAssignmentState
    {
        NoDelegation, InactiveDelegation, ActiveDelegation
    }
}