
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Cbi.SamaCheque.GetMinChequeInfo.Models.SubModels
{


    [XmlRoot(ElementName = "GetMinimumChequeInfoByIdChequeResponse", Namespace = "http://tempuri.org/")]
    public class GetMinimumChequeInfoByIdChequeResponseTest
    {
        [XmlElement(ElementName = "GetMinimumChequeInfoByIdChequeResult", Namespace = "http://tempuri.org/")]
        public GetMinimumChequeInfoByIdChequeResultTest GetMinimumChequeInfoByIdChequeResult { get; set; }
    }
}
