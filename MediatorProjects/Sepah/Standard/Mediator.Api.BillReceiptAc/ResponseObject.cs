using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Api.BillReceiptAc
{

    [XmlRoot(ElementName = "GetTempBAnkArrivalResult", Namespace = "http://tempuri.org/")]
    public class GetTempBAnkArrivalResult
    {
        [XmlElement(ElementName = "ErrCode", Namespace = "http://tempuri.org/")]
        public string ErrCode { get; set; }
        [XmlElement(ElementName = "ErrMessage", Namespace = "http://tempuri.org/")]
        public string ErrMessage { get; set; }
    }

    [XmlRoot(ElementName = "GetTempBAnkArrivalResponse", Namespace = "http://tempuri.org/")]
    public class GetTempBAnkArrivalResponse
    {
        [XmlElement(ElementName = "GetTempBAnkArrivalResult", Namespace = "http://tempuri.org/")]
        public GetTempBAnkArrivalResult GetTempBAnkArrivalResult { get; set; }
        [XmlAttribute(AttributeName = "xmlns")]
        public string Xmlns { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetTempBAnkArrivalResponse", Namespace = "http://tempuri.org/")]
        public GetTempBAnkArrivalResponse GetTempBAnkArrivalResponse { get; set; }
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
}
