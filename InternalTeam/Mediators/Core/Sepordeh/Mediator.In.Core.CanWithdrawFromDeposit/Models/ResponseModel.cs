using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.CanWithdrawFromDeposit.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.sima.CanWithdrawFromDepositDTO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "canWithdrawFromDeposit")]
        public string CanWithdrawFromDeposit { get; set; }
    }
}
