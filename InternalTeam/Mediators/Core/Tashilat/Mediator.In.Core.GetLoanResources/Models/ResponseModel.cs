using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetLoanResources.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.CreateLoanFileResourcesVO")]
    public class CreateLoanFileResourcesVO : GeneralVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }

    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.CreateLoanFileResourcesVO")]
        public List<CreateLoanFileResourcesVO> CreateLoanFileResourcesVO { get; set; }
    }
}
