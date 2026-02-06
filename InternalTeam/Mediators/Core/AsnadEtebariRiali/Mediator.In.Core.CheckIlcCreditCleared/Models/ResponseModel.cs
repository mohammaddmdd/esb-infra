using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.CheckIlcCreditCleared.Models
{
    [XmlRoot(ElementName = "com.fanap.business.lc.valueobjects.ilccredit.IlcCreditIsClearedVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "cleared")]
        public bool Cleared { get; set; }
    }
}
