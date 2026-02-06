using System.Xml.Serialization;

namespace Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models.ResponseModels
{

    [XmlRoot(ElementName = "WsoGetNameShenaseGhabzResponse", Namespace = "http://tempuri.org/")]
    public class ResponseShenaseGhabz
    {
        [XmlElement(ElementName = "WsoGetNameShenaseGhabzResult", Namespace = "http://tempuri.org/")]
        public string ShenaseGhabzResult { get; set; }
    }
}
