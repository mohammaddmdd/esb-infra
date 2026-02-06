using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.CanBeDeposited.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.sima.CanDepositFromDepositDTO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "canDepositFromDeposit")]
        public string CanDepositFromDeposit { get; set; }

    }
}