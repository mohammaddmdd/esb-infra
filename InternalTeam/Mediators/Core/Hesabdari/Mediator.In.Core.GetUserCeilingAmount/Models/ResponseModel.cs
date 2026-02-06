using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetUserCeilingAmount.Models
{
    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.MaxAmountServiceVO")]
    public class MaxAmountServiceVO
    {
        [XmlElement(ElementName = "personnelCode")]
        public string PersonnelCode { get; set; }
        [XmlElement(ElementName = "branchCode")]
        public string BranchCode { get; set; }
        [XmlElement(ElementName = "maxAmount")]
        public string MaxAmount { get; set; }
    }

    [XmlRoot(ElementName = "serviceVOList")]
    public class ServiceVOList
    {
        [XmlElement(ElementName = "com.fanap.business.gl.valueobjects.MaxAmountServiceVO")]
        public List<MaxAmountServiceVO> MaxAmountServiceVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.gl.valueobjects.AmountVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "serviceVOList")]
        public ServiceVOList ServiceVOList { get; set; }
    }
}
