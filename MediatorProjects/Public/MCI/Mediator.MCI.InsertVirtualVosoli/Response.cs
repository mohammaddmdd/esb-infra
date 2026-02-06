using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.MCI.InsertVirtualVosoli
{
    [XmlRoot(ElementName = "InsertVirtualVosoliResult", Namespace = "http:/10.20.8.200:8014/")]
    public class InsertVirtualVosoliResult
    {
        [XmlElement(ElementName = "string", Namespace = "http:/10.20.8.200:8014/")]
        public List<string> String { get; set; }
    }

    [XmlRoot(ElementName = "InsertVirtualVosoliResponse", Namespace = "http:/10.20.8.200:8014/")]
    public class InsertVirtualVosoliResponse
    {
        [XmlElement(ElementName = "InsertVirtualVosoliResult", Namespace = "http:/10.20.8.200:8014/")]
        public InsertVirtualVosoliResult InsertVirtualVosoliResult { get; set; }
        [XmlAttribute(AttributeName = "ns2", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns2 { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "InsertVirtualVosoliResponse", Namespace = "http:/10.20.8.200:8014/")]
        public InsertVirtualVosoliResponse InsertVirtualVosoliResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Header", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public string Header { get; set; }
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "SOAP-ENV", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string SOAPENV { get; set; }
    }


}
