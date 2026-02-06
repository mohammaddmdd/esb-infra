using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.StagnantDepositStatus.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.StagnantDepositDTO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "isStagnantDeposit")]
        public string IsStagnantDeposit { get; set; }

    }
}