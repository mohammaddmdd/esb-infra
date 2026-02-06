using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Mediator.ClientInfo.InquiryPayaSatna
{
    [XmlRoot(ElementName = "inquiryPayaVO")]
    public class InquiryPayaVO
    {
        [XmlElement(ElementName = "payaStatus")]
        public string PayaStatus { get; set; }
        [XmlElement(ElementName = "payaStatusCode")]
        public string PayaStatusCode { get; set; }
    }

    [XmlRoot(ElementName = "inquirySatnaVO")]
    public class InquirySatnaVO
    {
        [XmlElement(ElementName = "satnaStatus")]
        public string SatnaStatus { get; set; }
        [XmlElement(ElementName = "satnaStatusCode")]
        public string SatnaStatusCode { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.InquiryPayaSatnaVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "inquiryPayaVO")]
        public InquiryPayaVO InquiryPayaVO { get; set; }
        [XmlElement(ElementName = "inquirySatnaVO")]
        public InquirySatnaVO InquirySatnaVO { get; set; }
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
