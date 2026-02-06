using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchSignatureForCustomerByNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.IdentificationDocInfoVO")]
    public class IdentificationDocInfoVO
    {
        [XmlElement(ElementName = "signature")]
        public string Signature { get; set; }

        [XmlElement(ElementName = "identificationId")]
        public string IdentificationId { get; set; }

        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
    }

    [XmlRoot(ElementName = "identificationDocInfoVOList")]
    public class IdentificationDocInfoVOList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.IdentificationDocInfoVO")]
        public List<IdentificationDocInfoVO> IdentificationDocInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.IdentificationDocInfoResultVO")]
    public class IdentificationDocInfoResultVO : GeneralVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "index")]
        public string Index { get; set; }

        [XmlElement(ElementName = "identificationCount")]
        public string IdentificationCount { get; set; }

        [XmlElement(ElementName = "identificationDocInfoVOList")]
        public IdentificationDocInfoVOList IdentificationDocInfoVOList { get; set; }
    }
}
