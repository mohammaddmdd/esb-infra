using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;


namespace Mediator.In.Core.CheckingStatusIbanBlocking.Model
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.sima.IsDepositBlockedDTO")]
    public class IsDepositBlockedDTO : GeneralVO
    {
        [XmlElement(ElementName = "isBlocked")]
        public string IsBlocked { get; set; }
    }
}
