using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.InquiryDepositServices.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.InquiryDepositServicesVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "serviceName")]
        public string ServiceName { get; set; }
        [XmlElement(ElementName = "transactionId")]
        public string TransactionId { get; set; }
        [XmlElement(ElementName = "authorityUid")]
        public string AuthorityUid { get; set; }
        [XmlElement(ElementName = "date")]
        public string Date { get; set; }
        [XmlElement(ElementName = "time")]
        public string Time { get; set; }
        [XmlElement(ElementName = "ipAddress")]
        public string IpAddress { get; set; }
        [XmlElement(ElementName = "depositNumber")]
        public string DepositNumber { get; set; }
        [XmlElement(ElementName = "asyncTrackerId")]
        public string AsyncTrackerId { get; set; }
        [XmlElement(ElementName = "issueDocumentInfo")]
        public IssueDocumentInfo IssueDocumentInfo { get; set; }

    }
    [XmlRoot(ElementName = "issueDocumentInfo")]
    public class IssueDocumentInfo
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.service.valueobjects.IssueDocumentInfo")]
        public List<IssueDocument> IssueDocumentInfoList { get; set; }
    }
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.IssueDocumentInfo")]
    public class IssueDocument
    {
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "documentNumber")]
        public string DocumentNumber { get; set; }
        [XmlElement(ElementName = "statusValue")]
        public string StatusValue { get; set; }
        [XmlElement(ElementName = "statusCode")]
        public string StatusCode { get; set; }
        [XmlElement(ElementName = "transactionId")]
        public string TransactionId { get; set; }
        [XmlElement(ElementName = "asyncTrackerId")]
        public string AsyncTrackerId { get; set; }
        [XmlElement(ElementName = "transactionDate")]
        public string TransactionDate { get; set; }
    }
}
