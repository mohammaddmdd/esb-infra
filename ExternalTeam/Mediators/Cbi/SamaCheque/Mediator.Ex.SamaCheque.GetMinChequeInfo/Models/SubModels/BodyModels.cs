using System.Xml.Serialization;

namespace Mediator.Ex.SamaCheque.GetMinChequeInfo.Models.SubModels
{
    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class Body
    {
        [XmlElement(ElementName = "GetMinimumChequeInfoByIdChequeResponse", Namespace = "http://tempuri.org/")]
        public GetMinimumChequeInfoByIdChequeResponse GetMinimumChequeInfoByIdChequeResponse { get; set; }
    }
}
