using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.SearchCustomerByNumber.Models.BaseResponses
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.IdentificationDocInfoVO")]
    public class IdentificationDocInfo
    {
        [XmlElement(ElementName = "identificationDocsTypeValue")]
        public string IdentificationDocsTypeValue { get; set; }

        [XmlElement(ElementName = "identificationDocsTypeCode")]
        public string IdentificationDocsTypeCode { get; set; }

        [XmlElement(ElementName = "identificationDocInfoId")]
        public string IdentificationDocInfoId { get; set; }

        [XmlElement(ElementName = "identificationDocsType")]
        public string IdentificationDocsType { get; set; }
    }

    [XmlRoot(ElementName = "identificationDocInfoVOS")]
    public class IdentificationDocInfos
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.IdentificationDocInfoVO")]
        public List<IdentificationDocInfo> IdentificationDocInfo { get; set; }
    }
}