using System.Xml.Serialization;

namespace Mediator.Ex.CbiLoan.CustomerReception.Models
{
    [XmlRoot(ElementName = "CustomerReceptionResponse", Namespace = "http://tempuri.org/")]
    public class CustomerReceptionResponse
    {
        [XmlElement(ElementName = "CustomerReceptionResult", Namespace = "http://tempuri.org/")]
        public string CustomerReceptionResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "CustomerReceptionResponse", Namespace = "http://tempuri.org/")]
        public CustomerReceptionResponse CustomerReceptionResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}
