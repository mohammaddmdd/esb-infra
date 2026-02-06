using System.Xml.Serialization;

namespace Mediator.Ex.CbiLoan.CustomerReceptionVC.Models
{    
    [XmlRoot(ElementName = "CustomerReceptionVCResponse", Namespace = "http://tempuri.org/")]
    public class CustomerReceptionVCResponse
    {
        [XmlElement(ElementName = "CustomerReceptionVCResult", Namespace = "http://tempuri.org/")]
        public string CustomerReceptionVCResult { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "CustomerReceptionVCResponse", Namespace = "http://tempuri.org/")]
        public CustomerReceptionVCResponse CustomerReceptionVCResponse { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}
