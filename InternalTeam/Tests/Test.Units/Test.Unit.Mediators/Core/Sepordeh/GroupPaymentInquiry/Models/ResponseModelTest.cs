using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.Sepordeh.GroupPaymentInquiry.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.GroupPaymentInquiryVO")]
    public class ResponseModelTest
    {
        [XmlElement(ElementName = "fileName")]
        public string FileName { get; set; }

        [XmlElement(ElementName = "DateTime")]
        public string DateTime { get; set; }

        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }

        [XmlElement(ElementName = "state")]
        public string State { get; set; }

        [XmlElement(ElementName = "description")]
        public string Description { get; set; }

        [XmlElement(ElementName = "lineCount")]
        public string LineCount { get; set; }

        [XmlElement(ElementName = "totalAmount")]
        public string TotalAmount { get; set; }

        [XmlElement(ElementName = "totalCommissionACHAmount")]
        public string TotalCommissionACHAmount { get; set; }

        [XmlElement(ElementName = "totalCommissionSatnaAmount")]
        public string TotalCommissionSatnaAmount { get; set; }

        [XmlElement(ElementName = "errorFilePath")]
        public string ErrorFilePath { get; set; }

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
