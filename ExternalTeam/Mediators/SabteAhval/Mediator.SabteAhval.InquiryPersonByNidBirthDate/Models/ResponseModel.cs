using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.SabteAhval.InquiryPersonByNidBirthDate.Models
{
    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    [XmlRoot(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
    public class Envelope
    {
        public EnvelopeBody Body { get; set; }
    }

    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class EnvelopeBody
    {
        [XmlElement(Namespace = "http://est")]
        public getEstelam4Response getEstelam4Response { get; set; }
    }

    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true, Namespace = "http://est")]
    [XmlRoot(Namespace = "http://est", IsNullable = false)]
    public class getEstelam4Response
    {
        [XmlElement(Namespace = "")]
        public @return @return { get; set; }
    }

    [System.Serializable()]
    [System.ComponentModel.DesignerCategory("code")]
    [XmlType(AnonymousType = true)]
    [XmlRoot(Namespace = "", IsNullable = false)]
    public class @return
    {
        public string birthDate { get; set; }
        public string bookNo { get; set; }
        public string bookRow { get; set; }
        public string deathStatus { get; set; }
        public string family { get; set; }
        public string fatherName { get; set; }
        public string gender { get; set; }
        public string message { get; set; }
        public string name { get; set; }
        public string nin { get; set; }
        public string officeCode { get; set; }
        public string officeName { get; set; }
        public string shenasnameNo { get; set; }
        public string shenasnameSeri { get; set; }
        public string shenasnameSerial { get; set; }
        public string deathDate { get; set; }
        public string exceptionMessage { get; set; }
        public string zipcode { get; set; }
        public string zipcode_Desc { get; set; }
    }

    public class ExceptionMessage
    {
        [JsonProperty("exceptions")]
        public object Exceptions { get; set; }
    }
}
