using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.InquiryAssurance.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.AssuranceDetailsVO")]
    public class AssuranceDetailsVO : GeneralVO
    {
        [XmlElement(ElementName = "serial")]
        public string Serial { get; set; }
    }

}