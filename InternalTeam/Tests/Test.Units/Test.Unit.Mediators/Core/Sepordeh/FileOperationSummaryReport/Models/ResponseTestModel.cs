using ServiceBus.ApiGateway.Core.Business.CoreModels;
using System.Xml.Serialization;

namespace Test.Unit.Mediators.Core.Sepordeh.FileOperationSummaryReport.Models
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.service.valueobjects.TaskItemInfoDTO")]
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

        [XmlElement(ElementName = "useCaseName")]
        public string UseCaseName { get; set; }

        [XmlElement(ElementName = "creationDateAndTime")]
        public string CreationDateAndTime { get; set; }

        [XmlElement(ElementName = "userFullName")]
        public string UserFullName { get; set; }

        [XmlElement(ElementName = "todoTaskCount")]
        public string TodoTaskCount { get; set; }

        [XmlElement(ElementName = "runningTaskCount")]
        public string RunningTaskCount { get; set; }

        [XmlElement(ElementName = "inQueueTaskCount")]
        public string InQueueTaskCount { get; set; }

        [XmlElement(ElementName = "canceledTaskCount")]
        public string CanceledTaskCount { get; set; }

        [XmlElement(ElementName = "failTaskCount")]
        public string FailTaskCount { get; set; }

        [XmlElement(ElementName = "doneTaskCount")]
        public string DoneTaskCount { get; set; }

        [XmlElement(ElementName = "totalTaskCount")]
        public string TotalTaskCount { get; set; }

        [XmlElement(ElementName = "fileStatus")]
        public string FileStatus { get; set; }
    }
}