using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.Sepordeh.FileOperationErrorReport.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.FileErrorTaskItemVO")]
    public class ResponseTest
    {
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }

        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }

        [XmlElement(ElementName = "otherValues")]
        public otherValues OtherValues { get; set; }

        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }

        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }

        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }

        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }

        [XmlElement(ElementName = "fileErrorContent")]
        public string FileErrorContent { get; set; }

        [XmlElement(ElementName = "startDateTime")]
        public string StartDateTime { get; set; }

        [XmlElement(ElementName = "fileStatus")]
        public string FileStatus { get; set; }

        [XmlElement(ElementName = "identifier")]
        public string Identifier { get; set; }
    }
}
