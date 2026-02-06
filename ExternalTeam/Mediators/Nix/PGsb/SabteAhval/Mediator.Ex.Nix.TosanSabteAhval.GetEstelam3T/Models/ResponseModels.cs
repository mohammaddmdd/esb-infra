using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.Ex.Nix.TosanSabteAhval.GetEstelam3T.Models
{
    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    [XmlRootAttribute(Namespace = "http://schemas.xmlsoap.org/soap/envelope/", IsNullable = false)]
    public class Envelope
    {
        public EnvelopeBody Body { get; set; }
    }

    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true, Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class EnvelopeBody
    {
        [XmlElementAttribute(Namespace = "http://est")]
        public getEstelam3TResponse getEstelam3TResponse { get; set; }
    }

    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true, Namespace = "http://est")]
    [XmlRootAttribute(Namespace = "http://est", IsNullable = false)]
    public class getEstelam3TResponse
    {
        [XmlElementAttribute(Namespace = "")]
        public @return @return { get; set; }
    }

    [System.SerializableAttribute()]
    [System.ComponentModel.DesignerCategoryAttribute("code")]
    [XmlTypeAttribute(AnonymousType = true)]
    [XmlRootAttribute(Namespace = "", IsNullable = false)]
    public class @return
    {
        public estelam3TPersonInfoResult estelam3TPersonInfoResult { get; set; }

        public trackingInfo trackingInfo { get; set; }

        public serviceStatus serviceStatus { get; set; }
    }

    public class estelam3TPersonInfoResult
    {
        public string nin { get; set; }
        public string name { get; set; }
        public string family { get; set; }
        public string fatherName { get; set; }
        public string shenasnameSeri { get; set; }
        public string shenasnameNo { get; set; }
        public string shenasnameSerial { get; set; }
        public string birthDate { get; set; }
        public string gender { get; set; }
        public string deathStatus { get; set; }
        public string officeCode { get; set; }
        public string officeName { get; set; }
        public string bookNo { get; set; }
        public string bookRow { get; set; }
        public string message { get; set; }
        public string exceptionMessage { get; set; }
        public string deathDate { get; set; }
    }

    public class trackingInfo
    {
        public string responseTime { get; set; }
        public string conversationId { get; set; }
        public string signature { get; set; }
    }

    public class serviceStatus
    {
        public string message { get; set; }
        public string status { get; set; }
    }

    public class ExceptionMessage
    {
        [JsonProperty("exceptions")]
        public object Exceptions { get; set; }
    }
}
