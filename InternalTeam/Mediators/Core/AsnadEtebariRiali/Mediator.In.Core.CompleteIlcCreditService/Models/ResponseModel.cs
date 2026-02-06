using Mediator.In.Core.CompleteIlcCreditService.Models.ResponseModels;
using System.Xml.Serialization;

namespace Mediator.In.Core.CompleteIlcCreditService.Models
{
    [XmlRoot(ElementName = "list")]
    public class Response
    {
        [XmlElement(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.CompleteIlcCreditVO")]
        public ResponseCompleteIlcCreditVO CompleteIlcCreditVO { get; set; }
    }
}