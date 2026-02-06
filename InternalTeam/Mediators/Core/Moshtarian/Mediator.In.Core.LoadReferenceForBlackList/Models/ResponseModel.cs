using System.Xml.Serialization;

namespace Mediator.In.Core.LoadReferenceForBlackList.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.CustomerBasicInfoVO")]
    public class CustomerBasicInfoVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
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
    }

    [XmlRoot(ElementName = "customerBasicInfoVOList")]
    public class CustomerBasicInfoVOList
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.CustomerBasicInfoVO")]
        public List<CustomerBasicInfoVO> CustomerBasicInfoVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.CustomerBasicInfoResultVO")]
    public class CustomerBasicInfoResultVO
    {
        [XmlElement(ElementName = "customerBasicInfoVOList")]
        public CustomerBasicInfoVOList CustomerBasicInfoVOList { get; set; }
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
