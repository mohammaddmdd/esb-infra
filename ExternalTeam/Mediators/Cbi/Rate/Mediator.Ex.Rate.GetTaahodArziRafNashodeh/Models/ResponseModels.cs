using System.Xml.Serialization;

namespace Mediator.Ex.Rate.GetTaahodArziRafNashodeh.Models
{
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "getTaahodArziRafNashodehListResponse", Namespace = "http://webservice/")]
        public GetTaahodArziRafNashodehListResponse TaahodArziRafNashodehListResponse { get; set; }

        [XmlElement(ElementName = "Fault", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Fault Fault { get; set; }
    }

    [XmlRoot(ElementName = "getTaahodArziRafNashodehListResponse", Namespace = "http://webservice/")]
    public class GetTaahodArziRafNashodehListResponse
    {
        [XmlElement(ElementName = "return", Namespace = "")]
        public ReturnResult ReturnResult { get; set; }

    }

    [XmlRoot(ElementName = "return", Namespace = "")]
    public class ReturnResult
    {
        [XmlElement(ElementName = "darsadTaahodArziRafNashodeh")]
        public string DarsadTaahodArziRafNashodeh { get; set; }

        [XmlElement(ElementName = "mablagh")]
        public string Mablagh { get; set; }

        [XmlElement(ElementName = "mojaz")]
        public string Mojaz { get; set; }

        [XmlElement(ElementName = "shenasehMelliorShomarehKartBazargani")]
        public string ShenasehMelliorShomarehKartBazargani { get; set; }
    }

    [XmlRoot(ElementName = "Fault", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Fault
    {
        [XmlElement(ElementName = "faultcode", Namespace = "")]
        public string FaultCode { get; set; }

        [XmlElement(ElementName = "faultstring", Namespace = "")]
        public string FaultString { get; set; }

        [XmlElement(ElementName = "detail", Namespace = "")]
        public Detail Detail { get; set; }
    }

    [XmlRoot(ElementName = "detail", Namespace = "")]
    public class Detail
    {
        [XmlElement(Namespace = "")]
        public string RafTaahodArziWSException { get; set; }
    }

}

