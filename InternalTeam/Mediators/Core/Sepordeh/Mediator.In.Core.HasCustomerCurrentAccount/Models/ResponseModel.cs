using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.HasCustomerCurrentAccount.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.CustomerCurrentAccountVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "hasCurrentAccount")]
        public string HasCurrentAccount { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
    }
}