using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.IsActiveDepositByIban.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.sima.DepositActiveDTO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "isActiveDeposit")]
        public string IsActiveDeposit { get; set; }
    }
}