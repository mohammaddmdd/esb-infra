using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.CheckRealCustomerAgeService.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.RealAgeStatusVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "isUnder18YearsOld")]
        public string IsUnder18YearsOld { get; set; }
        [XmlElement(ElementName = "isGrowthOrder")]
        public string IsGrowthOrder { get; set; }
        [XmlElement(ElementName = "isInIncapableList")]
        public string IsInIncapableList { get; set; }
    }
}