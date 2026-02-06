using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.AddAssuranceUsage.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.AssuranceUsageVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }

        [XmlElement(ElementName = "assuranceSerial")]
        public string AssuranceSerial { get; set; }

        [XmlElement(ElementName = "operation")]
        public string Operation { get; set; }
    }
}
