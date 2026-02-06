using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models
{
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ResponseTest
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public BodyTest Body { get; set; }
    }
}
