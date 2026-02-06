using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetSpecialDeposit.Models
{
    [XmlRoot(ElementName = "list")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.SpecialDepositDTO")]
        public SpecialDepositDTO SpecialDepositDTO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.SpecialDepositDTO")]
    public class SpecialDepositDTO: GeneralVO
    {
        [XmlElement(ElementName = "depositNumberList")]
        public DepositNumberList DepositNumberList { get; set; }
    }

    [XmlRoot(ElementName = "depositNumberList")]
    public class DepositNumberList
    {
        [XmlElement(ElementName = "string")]
        public List<string> String { get; set; }
    }
}
