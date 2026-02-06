using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetRealCustomerShahkarByNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.RealCustomerShahkarInquiryVO")]
    public class RealCustomerShahkarInquiryVO
    {
        [XmlElement(ElementName = "shahkarInquiryId")]
        public string ShahkarInquiryId { get; set; }
        [XmlElement(ElementName = "cellPhoneNumber")]
        public string CellPhoneNumber { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
        [XmlElement(ElementName = "isSuccessMatching")]
        public bool? IsSuccessMatching { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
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
