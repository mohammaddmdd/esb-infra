using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.CreateRealCustomerV2.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchCustomerVO")]
    public class SearchCustomerVo : GeneralVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }      
        [XmlElement(ElementName = "updateCellPhoneVerificationStatus")]
        public string UpdateCellPhoneVerificationStatus { get; set; }
        [XmlElement(ElementName = "verifiedCellPhoneNumber")]
        public string VerifiedCellPhoneNumber { get; set; }
        [XmlElement(ElementName = "isEnable")]
        public string IsEnable { get; set; }
        [XmlElement(ElementName = "customerIdentificationDocs")]
        public CustomerIdentificationDocs CustomerIdentificationDocs { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.CustomerIdentificationDocsVO")]
    public class CustomerIdentificationDocsVO
    {
        [XmlElement(ElementName = "identificationDocsTypeId")]
        public string IdentificationDocsTypeId { get; set; }
        [XmlElement(ElementName = "identificationId")]
        public string IdentificationId { get; set; }
        [XmlElement(ElementName = "identificationDocsCode")]
        public string IdentificationDocsCode { get; set; }
        [XmlElement(ElementName = "isEnable")]
        public string IsEnable { get; set; }
        [XmlElement(ElementName = "customerIdentificationDocs")]
        public CustomerIdentificationDocs CustomerIdentificationDocs { get; set; }
    }

    [XmlRoot(ElementName = "customerIdentificationDocs")]
    public class CustomerIdentificationDocs
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.CustomerIdentificationDocsVO")]
        public List<CustomerIdentificationDocsVO> CustomerIdentificationDocsVO { get; set; }
    }
}
