using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetDepositValidator.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositValidationInfoVO")]
    public class DepositValidationInfoVO : GeneralVO
    {
        [XmlElement(ElementName = "isActive")]
        public string IsActive { get; set; }
        [XmlElement(ElementName = "isValidDeposit")]
        public string IsValidDeposit { get; set; }
    }
}
