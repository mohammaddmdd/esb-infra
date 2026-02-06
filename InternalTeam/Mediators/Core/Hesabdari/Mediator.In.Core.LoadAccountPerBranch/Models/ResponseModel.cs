using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.LoadAccountPerBranch.Models
{
    [XmlRoot(ElementName = "accountNumberDTO")]
    public class AccountNumberDTO
    {
        [XmlElement(ElementName = "accountNumber")]
        public string AccountNumber { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.AccountNumberVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "accountNumberDTO")]
        public AccountNumberDTO AccountNumberDTO { get; set; }
    }
}
