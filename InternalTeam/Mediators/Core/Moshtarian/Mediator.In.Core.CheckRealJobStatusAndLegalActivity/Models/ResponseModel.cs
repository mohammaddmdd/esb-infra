using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.CheckRealJobStatusAndLegalActivity.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.CustomerCheckResultVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "isValid")]
        public bool IsValid { get; set; }
    }
}
