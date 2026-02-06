using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Sepam.InquiryEtebarAsnadeiInSepam
{
    [XmlRoot(ElementName="RESBLCSMSV1", Namespace="http://isc.co.ir")]
    public class RESBLCSMSV1 {
        [XmlElement(ElementName="TRACKNO", Namespace="http://isc.co.ir")]
        public string TRACKNO { get; set; }
        [XmlElement(ElementName="LCNUMBER", Namespace="http://isc.co.ir")]
        public string LCNUMBER { get; set; }
        [XmlElement(ElementName="NATIONALID", Namespace="http://isc.co.ir")]
        public string NATIONALID { get; set; }
        [XmlElement(ElementName="LCInfo", Namespace="http://isc.co.ir")]
        public string LCInfo { get; set; }
        [XmlElement(ElementName="LCSTATUS", Namespace="http://isc.co.ir")]
        public string LCSTATUS { get; set; }
        [XmlElement(ElementName="RetCode", Namespace="http://isc.co.ir")]
        public string RetCode { get; set; }
        [XmlElement(ElementName="OPRDesc", Namespace="http://isc.co.ir")]
        public string OPRDesc { get; set; }
        [XmlAttribute(AttributeName="NS1", Namespace="http://www.w3.org/2000/xmlns/")]
        public string NS1 { get; set; }
    }

    [XmlRoot(ElementName="Body", Namespace="http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body {
        [XmlElement(ElementName="RESBLCSMSV1", Namespace="http://isc.co.ir")]
        public RESBLCSMSV1 RESBLCSMSV1 { get; set; }
    }

    [XmlRoot(ElementName="Envelope", Namespace="http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope {
        [XmlElement(ElementName="Body", Namespace="http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
        [XmlAttribute(AttributeName="soapenv", Namespace="http://www.w3.org/2000/xmlns/")]
        public string Soapenv { get; set; }
    }


}
