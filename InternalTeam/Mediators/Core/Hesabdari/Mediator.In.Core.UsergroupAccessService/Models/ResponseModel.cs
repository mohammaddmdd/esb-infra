using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.UsergroupAccessService.Models
{
    [XmlRoot(ElementName = "com.fanap.business.management.valueobjects.UsergroupAccessResponseVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "hasAccess")]
        public string HasAccess { get; set; }
    }
}
