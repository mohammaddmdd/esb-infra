using System.Xml.Serialization;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.ValidateDepositAmountForWithdraw.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.sima.CanWithdrawFromDepositDTO")]
    public class CanWithdrawFromDepositDTO : GeneralVO
    {
        [XmlElement(ElementName = "canWithdrawFromDeposit")]
        public string CanWithdrawFromDeposit { get; set; }
    }
}