using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.LoadMainMetadataCause.Models
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.MainMetaCauseTypeVO")]
    public class MainMetaCauseTypeVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "isCentralBankDefined")]
        public string IsCentralBankDefined { get; set; }
    }

    [XmlRoot(ElementName = "mainMetaCauseTypeVOS")]
    public class MainMetaCauseTypeVOS
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.MainMetaCauseTypeVO")]
        public List<MainMetaCauseTypeVO> MainMetaCauseTypeVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.MainMetaCauseTypesResultVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "mainMetaCauseTypeVOS")]
        public MainMetaCauseTypeVOS MainMetaCauseTypeVOS { get; set; }

    }
}