using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Samtak.DeleteAbzarPardakht
{
    [XmlRoot(ElementName = "errorList")]
    public class ErrorList
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "dsc")]
        public string Dsc { get; set; }
    }

    [XmlRoot(ElementName = "return", Namespace = "")]
    public class Return
    {
        [XmlElement(ElementName = "errorList")]
        public List<ErrorList> ErrorList { get; set; }
    }

    [XmlRoot(ElementName = "deleteAbzarPardakhtResponse", Namespace = "http://webservice/")]
    public class DeleteAbzarPardakhtResponse
    {
        [XmlElement(ElementName = "return", Namespace = "")]
        public Return Return { get; set; }
        [XmlAttribute(AttributeName = "ns2", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns2 { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "deleteAbzarPardakhtResponse", Namespace = "http://webservice/")]
        public DeleteAbzarPardakhtResponse DeleteAbzarPardakhtResponse { get; set; }
        [XmlElement(ElementName = "Fault", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Fault Fault { get; set; }

    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "soap", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Soap { get; set; }
    }

    [XmlRoot(ElementName = "Fault", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Fault
    {
        [XmlElement(ElementName = "faultcode", Namespace = "")]
        public string FaultCode { get; set; }
        [XmlElement(ElementName = "faultstring", Namespace = "")]
        public string FaultString { get; set; }
    }



}
