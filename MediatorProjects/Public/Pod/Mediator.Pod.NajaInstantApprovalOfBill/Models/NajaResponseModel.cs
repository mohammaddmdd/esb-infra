using System.Xml.Serialization;

namespace Mediator.Pod.NajaInstantApprovalOfBill.Models
{
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "soap", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string soap { get; set; }
    }
    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "addInfoResponse", Namespace = "http://core.webservice.bank.banking.rahvar.nrdc.com/")]
        public AddInfoResponse AddInfoResponse { get; set; }
    }
    [XmlRoot(ElementName = "addInfoResponse", Namespace = "http://core.webservice.bank.banking.rahvar.nrdc.com/")]
    public class AddInfoResponse
    {
        [XmlElement(ElementName = "return", Namespace = "")]
        public Return Return { get; set; }
        [XmlAttribute(AttributeName = "ns1", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns1 { get; set; }
    }
    [XmlRoot(ElementName = "return", Namespace = "")]   
    public class Return
    {
        [XmlAttribute(AttributeName = "ns2", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns2 { get; set; }
        [XmlAttribute(AttributeName = "ns3", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Ns3 { get; set; }
        [XmlElement(ElementName = "errorCode", Namespace = "")]
        public int ErrorCode { get; set; }
        [XmlElement(ElementName = "message", Namespace = "")]
        public string Message { get; set; }
        [XmlElement(ElementName = "version", Namespace = "")]
        public decimal Version { get; set; }
    }
}
