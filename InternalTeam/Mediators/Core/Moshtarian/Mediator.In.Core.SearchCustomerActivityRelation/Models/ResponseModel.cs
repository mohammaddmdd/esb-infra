using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchCustomerActivityRelation.Models
{

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchRelationCustomerVO")]
    public class SearchRelationCustomerVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "relationMessage")]
        public string RelationMessage { get; set; }
        [XmlElement(ElementName = "relationSharedCustomerVOList")]
        public RelationSharedCustomerVOList RelationSharedCustomerVOList { get; set; }
    }

    [XmlRoot(ElementName = "relationType")]
    public class RelationType
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.RelationSharedCustomerVO")]
    public class RelationSharedCustomerVO
    {
        [XmlElement(ElementName = "relatedCustomerNumber")]
        public string RelatedCustomerNumber { get; set; }
        [XmlElement(ElementName = "relatedCertificateNumberOrRegisterNumber")]
        public string RelatedCertificateNumberOrRegisterNumber { get; set; }
        [XmlElement(ElementName = "relatedBirthDateOrRegisterDate")]
        public string RelatedBirthDateOrRegisterDate { get; set; }
        [XmlElement(ElementName = "relatedFirstName")]
        public string RelatedFirstName { get; set; }
        [XmlElement(ElementName = "relatedLastName")]
        public string RelatedLastName { get; set; }
        [XmlElement(ElementName = "relatedFatherName")]
        public string RelatedFatherName { get; set; }
        [XmlElement(ElementName = "relatedName")]
        public string RelatedName { get; set; }
        [XmlElement(ElementName = "relatedCompanyType")]
        public string RelatedCompanyType { get; set; }
        [XmlElement(ElementName = "relatedRegisterLocation")]
        public string RelatedRegisterLocation { get; set; }
        [XmlElement(ElementName = "relationType")]
        public RelationType RelationType { get; set; }
    }

    [XmlRoot(ElementName = "relationSharedCustomerVOList")]
    public class RelationSharedCustomerVOList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.RelationSharedCustomerVO")]
        public List<RelationSharedCustomerVO> RelationSharedCustomerVO { get; set; }
    }

    [XmlRoot(ElementName = "searchRelationCustomerVOList")]
    public class SearchRelationCustomerVOList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchRelationCustomerVO")]
        public List<SearchRelationCustomerVO> SearchRelationCustomerVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchRelationCustomerResultVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "searchRelationCustomerVOList")]
        public SearchRelationCustomerVOList SearchRelationCustomerVOList { get; set; }
    }
}
