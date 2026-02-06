using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.UpdateCustomerInformation.Models
{
   
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.ReturnMessageForEsbService")]
    public class ResponseModel:GeneralVO
    {
    [XmlElement(ElementName = "customerNumber")]
    public string CustomerNumber { get; set; }
   }
}
