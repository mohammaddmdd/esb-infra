
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models.SubModels
{

    [XmlRoot(ElementName = "Body", Namespace = "http://schemas.xmlsoap.org/soap/envelope/")]
    public class BodyTest
    {
        [XmlElement(ElementName = "GetMinimumChequeInfoByIdChequeResponse", Namespace = "http://tempuri.org/")]
        public GetMinimumChequeInfoByIdChequeResponseTest GetMinimumChequeInfoByIdChequeResponse { get; set; }
    }
}
