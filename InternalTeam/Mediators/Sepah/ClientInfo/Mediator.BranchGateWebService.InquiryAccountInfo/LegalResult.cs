using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Xml.Serialization;

namespace Mediator.BranchGateWebService.InquiryAccountInfo
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbLegalCustomerVO")]
    public class SearchEsbLegalCustomerVO : Customer
    {
        [XmlElement(ElementName = "nameDescPe")]
        public string NameDescPe { get; set; }
        [XmlElement(ElementName = "nationalId")]
        public string NationalId { get; set; }
        [XmlElement(ElementName = "registerDate")]
        public string RegisterDate { get; set; }
        [XmlElement(ElementName = "registerNumber")]
        public string RegisterNumber { get; set; }
        [XmlElement(ElementName = "registerLocation")]
        public string RegisterLocation { get; set; }
        [XmlElement(ElementName = "state")]
        public string State { get; set; }
        [XmlElement(ElementName = "registerCountry")]
        public string RegisterCountry { get; set; }
        [XmlElement(ElementName = "universalId")]
        public string UniversalId { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "companyType")]
        public string CompanyType { get; set; }
        [XmlElement(ElementName = "email")]
        public string Email { get; set; }
    }
}
