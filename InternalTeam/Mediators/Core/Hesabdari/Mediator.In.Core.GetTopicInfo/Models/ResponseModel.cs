using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetTopicInfo.Models
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.TopicInfoServiceVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "serviceVOList")]
        public ServiceVOList ServiceVOList { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.TopicResultVO")]
    public class TopicResultVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "comment")]
        public string Comment { get; set; }
        [XmlElement(ElementName = "convertable")]
        public string Convertable { get; set; }
        [XmlElement(ElementName = "defaultMaxAmount")]
        public string DefaultMaxAmount { get; set; }
        [XmlElement(ElementName = "defaultMinAmount")]
        public string DefaultMinAmount { get; set; }
        [XmlElement(ElementName = "level")]
        public string Level { get; set; }
        [XmlElement(ElementName = "opposite")]
        public string Opposite { get; set; }
        [XmlElement(ElementName = "oppositeTopicCode")]
        public string OppositeTopicCode { get; set; }
        [XmlElement(ElementName = "oppositeTopicComment")]
        public string OppositeTopicComment { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "groupName")]
        public string GroupName { get; set; }
        [XmlElement(ElementName = "typeName")]
        public string TypeName { get; set; }
        [XmlElement(ElementName = "underlineOrOverlineName")]
        public string UnderlineOrOverlineName { get; set; }
        [XmlElement(ElementName = "openableAccountNumberName")]
        public string OpenableAccountNumberName { get; set; }
        [XmlElement(ElementName = "permanentOrTemporaryName")]
        public string PermanentOrTemporaryName { get; set; }
        [XmlElement(ElementName = "flowKeepingStyleName")]
        public string FlowKeepingStyleName { get; set; }
        [XmlElement(ElementName = "contentName")]
        public string ContentName { get; set; }
        [XmlElement(ElementName = "branchName")]
        public string BranchName { get; set; }
        [XmlElement(ElementName = "notLockedAccount")]
        public string NotLockedAccount { get; set; }
    }

    [XmlRoot(ElementName = "serviceVOList")]
    public class ServiceVOList
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.TopicResultVO")]
        public List<TopicResultVO> TopicResultVO { get; set; }
    }

}