using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.BoxStampAccountNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.BoxStampAccountNumberResponseVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "boxStampAccountNumber")]
        public string BoxStampAccountNumber { get; set; }
    }
}