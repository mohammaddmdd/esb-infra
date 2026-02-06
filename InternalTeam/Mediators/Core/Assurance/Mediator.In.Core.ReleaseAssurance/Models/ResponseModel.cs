using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.ReleaseAssurance.Models
{
    [XmlRoot(ElementName = "com.fanap.business.cmplexpenditure.valueobjects.servicevo.assurance.ReleaseAssuranceServiceVO")]
    public class ReleaseAssuranceServiceVO : GeneralVO
    {
        [XmlElement(ElementName = "isReleased")]
        public string IsReleased { get; set; }
        [XmlElement(ElementName = "isEscrowed")]
        public string IsEscrowed { get; set; }
        [XmlElement(ElementName = "needEscrow")]
        public string NeedEscrow { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        
    }
}
