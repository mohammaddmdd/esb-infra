using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.InternetPackActivation
{
    [XmlRoot(ElementName = "Param")]
    public class Param
    {
        [XmlElement(ElementName = "Name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "Value")]
        public string Value { get; set; }
    }

    [XmlRoot(ElementName = "Details")]
    public class Details
    {
        [XmlElement(ElementName = "Param")]
        public List<Param> Param { get; set; }
    }

    [XmlRoot(ElementName = "ClientResponse")]
    public class ClientResponse
    {
        [XmlElement(ElementName = "FeatureId")]
        public string FeatureId { get; set; }
        [XmlElement(ElementName = "ClientTxnId")]
        public string ClientTxnId { get; set; }
        [XmlElement(ElementName = "ChannelId")]
        public string ChannelId { get; set; }
        [XmlElement(ElementName = "RequestTimestamp")]
        public string RequestTimestamp { get; set; }
        [XmlElement(ElementName = "ResponseTimestamp")]
        public string ResponseTimestamp { get; set; }
        [XmlElement(ElementName = "ResponseTxnId")]
        public string ResponseTxnId { get; set; }
        [XmlElement(ElementName = "CommandStatus")]
        public string CommandStatus { get; set; }
        [XmlElement(ElementName = "ResultCode")]
        public int ResultCode { get; set; }
        [XmlElement(ElementName = "ResponseMessage")]
        public string ResponseMessage { get; set; }
        [XmlElement(ElementName = "Details")]
        public Details Details { get; set; }
    }

    [XmlRoot(ElementName = "processRequestResponse", Namespace = "http://ws.adapter.imp.erefill.sixdee.com/")]
    public class ProcessRequestResponse
    {
        [XmlElement(ElementName = "ClientResponse")]
        public ClientResponse ClientResponse { get; set; }
        [XmlAttribute(AttributeName = "ns2", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns2 { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "processRequestResponse", Namespace = "http://ws.adapter.imp.erefill.sixdee.com/")]
        public ProcessRequestResponse ProcessRequestResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "soap", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Soap { get; set; }
    }
}
