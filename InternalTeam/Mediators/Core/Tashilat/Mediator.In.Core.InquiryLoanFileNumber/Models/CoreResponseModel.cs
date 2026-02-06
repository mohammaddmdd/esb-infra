using System.Xml.Serialization;

namespace Mediator.In.Core.InquiryLoanFileNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.InquiryLoanFileNumberVO")]
    public class InquiryLoanFileNumberVO
    {
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }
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

    [XmlRoot(ElementName = "list")]
    public class CoreResponseModel
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.InquiryLoanFileNumberVO")]
        public InquiryLoanFileNumberVO InquiryLoanFileNumberVO { get; set; }
    }
}
