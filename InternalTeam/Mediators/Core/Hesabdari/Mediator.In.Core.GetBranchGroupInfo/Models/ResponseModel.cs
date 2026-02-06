using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetBranchGroupInfo.Models
{

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.BranchVO")]
    public class BranchVO
    {
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "swiftCode")]
        public string SwiftCode { get; set; }
        [XmlElement(ElementName = "samCode")]
        public string SamCode { get; set; }
    }

    [XmlRoot(ElementName = "serviceVOList")]
    public class ServiceVOList
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.BranchVO")]
        public List<BranchVO> BranchVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.BranchGroupInfoServiceVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "serviceVOList")]
        public ServiceVOList ServiceVOList { get; set; }

    }
}
