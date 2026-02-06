using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.IsDepositAmountAvailableForWithdraw.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.sima.DepositAmountAvailableForWithdrawDTO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "isDepositAmountAvailableForWithdraw")]
        public string IsDepositAmountAvailableForWithdraw { get; set; }
    }
}
