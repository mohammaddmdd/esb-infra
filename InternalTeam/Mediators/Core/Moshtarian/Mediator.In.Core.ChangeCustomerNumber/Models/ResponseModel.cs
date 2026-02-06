using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;
namespace Mediator.In.Core.ChangeCustomerNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.ChangedCustomerVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "oldCustomerNumber")]
        public string OldCustomerNumber { get; set; }
        [XmlElement(ElementName = "newCustomerNumber")]
        public string NewCustomerNumber { get; set; }
    }

}
