using Mediator.Ex.SamaCheque.GetMinChequeInfo.Models.SubModels;
using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.GetMinChequeInfo.Models
{
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Response
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }
}
