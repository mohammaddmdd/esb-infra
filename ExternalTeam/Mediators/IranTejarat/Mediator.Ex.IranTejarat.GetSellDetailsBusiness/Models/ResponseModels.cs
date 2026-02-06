using Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models.SubModels;
using System.Xml.Serialization;

namespace Mediator.Ex.IranTejarat.GetSellDetailsBusiness.Models
{
    [XmlRoot(ElementName = "Envelope", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Envelope
    {
        [XmlElement(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
        public Body Body { get; set; }
    }       
}
