using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.ValidateTopicService.Models
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.ValidateTopicResponseVO")]
    public class ValidateTopicResponseVO : GeneralVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "topicCode")]
        public string TopicCode { get; set; }
        [XmlElement(ElementName = "comment")]
        public string Comment { get; set; }
        [XmlElement(ElementName = "type")]
        public string Type { get; set; }
        [XmlElement(ElementName = "openableAccountnumberType")]
        public string OpenableAccountnumberType { get; set; }
        [XmlElement(ElementName = "underlineOrOverline")]
        public string UnderlineOrOverline { get; set; }
        [XmlElement(ElementName = "active")]
        public string Active { get; set; }
        [XmlElement(ElementName = "level")]
        public string Level { get; set; }
        [XmlElement(ElementName = "group")]
        public string Group { get; set; }
        [XmlElement(ElementName = "permanentOrTemporary")]
        public string PermanentOrTemporary { get; set; }
        [XmlElement(ElementName = "flowKeepingStyle")]
        public string FlowKeepingStyle { get; set; }
        [XmlElement(ElementName = "notLockedAccount")]
        public string NotLockedAccount { get; set; }
        [XmlElement(ElementName = "bankBookId")]
        public string BankBookId { get; set; }
        [XmlElement(ElementName = "parentTopicId")]
        public string ParentTopicId { get; set; }
        [XmlElement(ElementName = "oppositeTopicId")]
        public string OppositeTopicId { get; set; }
        [XmlElement(ElementName = "equivalentTopicCode")]
        public string EquivalentTopicCode { get; set; }
    }
}