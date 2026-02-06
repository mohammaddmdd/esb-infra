using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchCustomerImageInquiryInfoByCustomerNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.CustomerImageInquiryInfoVO")]
    public class CustomerImageInquiryInfoVO
    {
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "lastInquiryDate")]
        public string LastInquiryDate { get; set; }
        [XmlElement(ElementName = "base64signature")]
        public string Base64signature { get; set; }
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