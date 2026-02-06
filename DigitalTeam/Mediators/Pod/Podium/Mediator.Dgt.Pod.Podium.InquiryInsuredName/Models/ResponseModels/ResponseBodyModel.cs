using System.Xml.Serialization;

namespace Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models.ResponseModels
{
    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class ResponseBody
    {
        [XmlElement(ElementName = "WsoGetNameShenaseGhabzResponse", Namespace = "http://tempuri.org/")]
        public ResponseShenaseGhabz ShenaseGhabzResponse { get; set; }
    }
}
