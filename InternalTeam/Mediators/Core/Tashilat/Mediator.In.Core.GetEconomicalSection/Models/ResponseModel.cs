using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.GetEconomicalSection.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.CreateLoanFileEconomicalSectionVO")]
    public class CreateLoanFileEconomicalSectionVO : GeneralVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.CreateLoanFileEconomicalSectionVO")]
        public List<CreateLoanFileEconomicalSectionVO> CreateLoanFileEconomicalSectionVO { get; set; }
    }

}
