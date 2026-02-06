using System.Xml.Serialization;

namespace Mediator.Sepam.InquiryGuaranteeInSepam
{

    [XmlRoot(ElementName = "RESBLGSMSV1", Namespace = "http://isc.co.ir")]
    public class RESBLGSMSV1
    {
        [XmlElement(ElementName = "TRACKNO", Namespace = "http://isc.co.ir")]
        public string TRACKNO { get; set; }
        [XmlElement(ElementName = "LGNUMBER", Namespace = "http://isc.co.ir")]
        public string LGNUMBER { get; set; }
        [XmlElement(ElementName = "NATIONALID", Namespace = "http://isc.co.ir")]
        public string NATIONALID { get; set; }
        [XmlElement(ElementName = "LGInfo", Namespace = "http://isc.co.ir")]
        public string LGInfo { get; set; }
        [XmlElement(ElementName = "LGSTATUS", Namespace = "http://isc.co.ir")]
        public string LGSTATUS { get; set; }
        [XmlElement(ElementName = "ISSUSPENDED", Namespace = "http://isc.co.ir")]
        public string ISSUSPENDED { get; set; }
        [XmlElement(ElementName = "ISDEPTOR", Namespace = "http://isc.co.ir")]
        public string ISDEPTOR { get; set; }
        [XmlElement(ElementName = "RetCode", Namespace = "http://isc.co.ir")]
        public string RetCode { get; set; }
        [XmlElement(ElementName = "OPRDesc", Namespace = "http://isc.co.ir")]
        public string OPRDesc { get; set; }
        [XmlAttribute(AttributeName = "io", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Io { get; set; }
    }

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "RESBLGSMSV1", Namespace = "http://isc.co.ir")]
        public RESBLGSMSV1 RESBLGSMSV1 { get; set; }
    }

    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName = "soapenv", Namespace = "http://www.w3.org/2000/xmlns/")]
        public string Soapenv { get; set; }
    }
}
