using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.CanDepositFromDeposit.Models
{

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.sima.DepositFromDepositDTO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "canDepositFromDeposit")]
        public bool CanDepositFromDeposit { get; set; }
    }
}
