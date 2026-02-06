using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetCustomerInfoByDeposit.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositsCustomersInfoDTO")]
    public class DepositsCustomersInfo
    {
        [XmlElement(ElementName = "nationalId")]
        public string NationalId { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "customerRelationValue")]
        public string CustomerRelationValue { get; set; }
        [XmlElement(ElementName = "customerRelationCode")]
        public string CustomerRelationCode { get; set; }
        [XmlElement(ElementName = "relationValidationStartDate")]
        public string RelationValidationStartDate { get; set; }
        [XmlElement(ElementName = "relationValidationEndDate")]
        public string RelationValidationEndDate { get; set; }
    }

    [XmlRoot(ElementName = "depositsCustomersInfos")]
    public class DepositsCustomersInfos
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositsCustomersInfoDTO")]
        public List<DepositsCustomersInfo> DepositsCustomersInfo { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.DepositsCustomersInfo")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "depositsCustomersInfos")]
        public DepositsCustomersInfos DepositsCustomersInfos { get; set; }
    }
}
