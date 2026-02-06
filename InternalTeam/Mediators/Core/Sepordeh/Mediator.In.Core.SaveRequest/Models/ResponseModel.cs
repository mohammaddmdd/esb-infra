using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.SaveRequest.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.smartbranch.SmartBranchResponseDTO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "identifier")]
        public string Identifier { get; set; }

        [XmlElement(ElementName = "serviceName")]
        public string ServiceName { get; set; }
    }
}
