using System.Xml.Serialization;

namespace Mediator.In.Core.EnableMandate.Models
{
    [XmlRoot(ElementName = "com.fanap.business.report.valueobjects.directdebit.EnableMandateServiceVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "mandateRequestId")]
        public string MandateRequestId { get; set; }

        [XmlElement(ElementName = "latestDescription")]
        public string LatestDescription { get; set; }

        [XmlElement(ElementName = "state")]
        public string State { get; set; }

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
