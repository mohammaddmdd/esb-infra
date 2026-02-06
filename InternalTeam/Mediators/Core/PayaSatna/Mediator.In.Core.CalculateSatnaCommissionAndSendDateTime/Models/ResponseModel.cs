using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.CalculateSatnaCommissionAndSendDateTime.Models
{
    [XmlRoot(ElementName = "com.fanap.business.satna.valueobjects.SatnaCommissionAndSendTimeReturnVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "sendDateToCentralBank")]
        public string SendDateToCentralBank { get; set; }

        [XmlElement(ElementName = "sendTimeToCentralBank")]
        public string SendTimeToCentralBank { get; set; }

        [XmlElement(ElementName = "commissionAmount")]
        public string CommissionAmount { get; set; }
    }
}
