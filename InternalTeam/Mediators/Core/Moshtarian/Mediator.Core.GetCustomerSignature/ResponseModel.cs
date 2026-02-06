using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Core.GetCustomerSignature
{
    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.SignatureVO")]
    public class SignatureVO
    {
        [XmlElement(ElementName = "image")]
        public string Image { get; set; }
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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
    }

    [XmlRoot(ElementName = "customerSignatures")]
    public class CustomerSignatures
    {
        [XmlElement(ElementName = "com.fanap.business.deposit.valueobjects.SignatureVO")]
        public List<SignatureVO> SignatureVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.deposit.valueobjects.CustomerSignatureVO")]
    public class CustomerSignatureVO
    {
        [XmlElement(ElementName = "customerSignatures")]
        public CustomerSignatures CustomerSignatures { get; set; }
        [XmlElement(ElementName = "customerNumber")]
        public string CustomerNumber { get; set; }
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