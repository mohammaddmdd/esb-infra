using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.LoadLegalCustomerAllRelations.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO")]
    public class SearchEsbCustomerRelationVO
    {
        [XmlElement(ElementName = "endDate")]
        public string EndDate { get; set; }
        [XmlElement(ElementName = "removeDate")]
        public string RemoveDate { get; set; }
        [XmlElement(ElementName = "startDate")]
        public string StartDate { get; set; }
        [XmlElement(ElementName = "relatedCustomerNumber")]
        public string RelatedCustomerNumber { get; set; }
        [XmlElement(ElementName = "relatedCustomerLastName")]
        public string RelatedCustomerLastName { get; set; }
        [XmlElement(ElementName = "relatedCustomerFirstName")]
        public string RelatedCustomerFirstName { get; set; }
        [XmlElement(ElementName = "relatedCustomerNationalCode")]
        public string RelatedCustomerNationalCode { get; set; }
        [XmlElement(ElementName = "relatedCustomerName")]
        public string RelatedCustomerName { get; set; }
        [XmlElement(ElementName = "statusId")]
        public string StatusId { get; set; }
        [XmlElement(ElementName = "statusValue")]
        public string StatusValue { get; set; }
        [XmlElement(ElementName = "relationTypeId")]
        public string RelationTypeId { get; set; }
        [XmlElement(ElementName = "relationTypeValue")]
        public string RelationTypeValue { get; set; }
        [XmlElement(ElementName = "manualId")]
        public string ManualId { get; set; }
        [XmlElement(ElementName = "sharePercent")]
        public string SharePercent { get; set; }
        [XmlElement(ElementName = "proxyNumber")]
        public string ProxyNumber { get; set; }
        [XmlElement(ElementName = "customer3")]
        public string Customer3 { get; set; }
        [XmlElement(ElementName = "UnLimitedDate")]
        public string UnLimitedDate { get; set; }
        [XmlElement(ElementName = "votingRights")]
        public string VotingRights { get; set; }
    }

    [XmlRoot(ElementName = "esbCustomerRelationVOS")]
    public class EsbCustomerRelationVOS
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbCustomerRelationVO")]
        public List<SearchEsbCustomerRelationVO> SearchEsbCustomerRelationVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.SearchEsbRelationVO")]
    public class SearchEsbRelationVO
    {
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "nationalCode")]
        public string NationalCode { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "esbCustomerRelationVOS")]
        public EsbCustomerRelationVOS EsbCustomerRelationVOS { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

}

