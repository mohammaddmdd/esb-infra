using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetCustomerCurrentDepositsInfo.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CurrentDepositInfoVO")]
    public class CurrentDepositInfoVO
    {
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }

        [XmlElement(ElementName = "isActiveDeposit")]
        public bool IsActiveDeposit { get; set; }

        [XmlElement(ElementName = "individualOrSharedDeposit")]
        public string IndividualOrSharedDeposit { get; set; }
    }

    [XmlRoot(ElementName = "depositInfoVOs")]
    public class DepositInfoVOs
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.CurrentDepositInfoVO")]
        public List<CurrentDepositInfoVO> CurrentDepositInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerCurrentDepositsInfoVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "depositInfoVOs")]
        public DepositInfoVOs DepositInfoVOs { get; set; }
    }
}
