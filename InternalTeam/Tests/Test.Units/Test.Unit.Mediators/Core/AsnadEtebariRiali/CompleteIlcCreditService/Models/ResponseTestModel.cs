using System.Xml.Serialization;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Models.ResponseModels;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.CompleteIlcCreditService.Models
{
    [XmlRoot(ElementName = "list")]
    public class ResponseTest
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.CompleteIlcCreditVO")]
        public ResponseCompleteIlcCreditVOTest CompleteIlcCreditVO { get; set; }
    }
}