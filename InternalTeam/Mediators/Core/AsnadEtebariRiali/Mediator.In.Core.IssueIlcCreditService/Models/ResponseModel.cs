using Mediator.In.Core.IssueIlcCreditService.Models.ResponseModels;
using System.Xml.Serialization;

namespace Mediator.In.Core.IssueIlcCreditService.Models
{
    [XmlRoot(ElementName = "list")]
    public class Response
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IssueCreditVO")]
        public ResponseIssueCreditVO IssueCreditVO { get; set; }
    }
}
