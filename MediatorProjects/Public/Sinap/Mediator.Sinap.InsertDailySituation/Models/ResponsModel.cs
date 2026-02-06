using System;
using System.Xml.Serialization;

namespace Mediator.Sinap.InsertDailySituation.Models
{
    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    [XmlRoot(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
    public class Envelope
    {
        public EnvelopeBody Body { get; set; }
    }

    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class EnvelopeBody
    {
        [XmlElement(ElementName = "InsertResponse", Namespace = "http://tempuri.org/")]
        public InsertResponse InsertResponse { get; set; }

        public EnvelopeBodyFault Fault { get; set; }
    }

    [XmlRoot(ElementName = "InsertResponse", Namespace = "http://tempuri.org/")]
    public class InsertResponse
    {
        [XmlElement(ElementName = "InsertResult", Namespace = "http://tempuri.org/")]
        public string InsertResult { get; set; }
    }

    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class EnvelopeBodyFault
    {
        [XmlElement(Namespace = "")]
        public string faultcode { get; set; }

        [XmlElement(Namespace = "")]
        public faultstring faultstring { get; set; }

        [XmlElement(Namespace = "")]
        public detail detail { get; set; }
    }


    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class faultstring
    {
        [XmlAttribute(Form = System.Xml.Schema.XmlSchemaForm.Qualified, Namespace = "http://www.w3.org/XML/1998/namespace")]
        public string lang { get; set; }
    }


    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class detail
    {
        [XmlElement(Namespace = "http://schemas.datacontract.org/2004/07/DailySituationServiceLibrary.Exception")]
        public SinapException SinapException { get; set; }
    }


    [Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true, Namespace = "http://schemas.datacontract.org/2004/07/DailySituationServiceLibrary.Exception")]
    [XmlRoot(Namespace = "http://schemas.datacontract.org/2004/07/DailySituationServiceLibrary.Exception", IsNullable = false)]
    public class SinapException
    {
        public long ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string Id { get; set; }
        public string ParamName { get; set; }
        public string ParamValue { get; set; }
        public DateTime RaisedTime { get; set; }
    }
}
