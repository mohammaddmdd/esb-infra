using Mediator.In.Core.GetAllReasonTypes.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetAllReasonTypes.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.samat.ReasonTypeVO")]
    public class ReasonTypeVO : GeneralVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "description")]
        public string Name { get; set; }

    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.samat.ReasonTypeVO")]
        public List<ReasonTypeVO> ReasonTypeVO { get; set; }
    }

}
