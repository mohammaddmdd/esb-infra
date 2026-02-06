using System.Xml.Serialization;
using Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService.Models.ResponseModels;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.IssueIlcCreditService.Models
{
    [XmlRoot(ElementName = "list")]
    public class ResponseTest
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IssueCreditVO")]
        public ResponseIssueCreditVOTest IssueCreditVO { get; set; }
    }
}
