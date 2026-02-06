using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.Core.GetTransactionCodeFromTransactionId
{

    [XmlRoot(ElementName = "com.fanap.service.management.serviceobjects.ServiceTransactionReturnVO")]
    public class ServiceTransactionReturnVO
    {
        [XmlElement(ElementName = "transactionId")]
        public string TransactionId { get; set; }
        [XmlElement(ElementName = "transactionNumber")]
        public string TransactionNumber { get; set; }
        [XmlElement(ElementName = "date")]
        public string Date { get; set; }
        [XmlElement(ElementName = "time")]
        public string Time { get; set; }
        [XmlElement(ElementName = "ipAddress")]
        public string IpAddress { get; set; }
        [XmlElement(ElementName = "authorityUid")]
        public string AuthorityUid { get; set; }
        [XmlElement(ElementName = "serviceName")]
        public string ServiceName { get; set; }
        [XmlElement(ElementName = "usecaseList")]
        public string UsecaseList { get; set; }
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
