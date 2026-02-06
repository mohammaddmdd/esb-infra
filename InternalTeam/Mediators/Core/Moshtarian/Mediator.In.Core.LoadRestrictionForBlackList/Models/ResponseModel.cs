using System.Xml.Serialization;

namespace Mediator.In.Core.LoadRestrictionForBlackList.Models
{
    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.BlackListRestrictionDetailVO")]
    public class BlackListRestrictionDetailVO
    {
        [XmlElement(ElementName = "restrictionCode")]
        public string Code { get; set; }
        [XmlElement(ElementName = "subSystemValue")]
        public string SubSystemValue { get; set; }
        [XmlElement(ElementName = "restrictionId")]
        public string Id { get; set; }
        [XmlElement(ElementName = "restrictionValue")]
        public string Name { get; set; }
    }

    [XmlRoot(ElementName = "blackListRestrictionDetailVOS")]
    public class BlackListRestrictionDetailVOS
    {
        [XmlElement(ElementName = "com.fanap.business.customer.valueobjects.BlackListRestrictionDetailVO")]
        public List<BlackListRestrictionDetailVO> BlackListRestrictionDetailVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.customer.valueobjects.BlackListRestrictionGeneralVO")]
    public class BlackListRestrictionGeneralVO
    {
        [XmlElement(ElementName = "blackListRestrictionDetailVOS")]
        public BlackListRestrictionDetailVOS BlackListRestrictionDetailVOS { get; set; }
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
