using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.CreateAndDeactiveCustomerAddress.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.EsbCustomerAddressVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "status")]
        public string Status { get; set; }

        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
    }
}
