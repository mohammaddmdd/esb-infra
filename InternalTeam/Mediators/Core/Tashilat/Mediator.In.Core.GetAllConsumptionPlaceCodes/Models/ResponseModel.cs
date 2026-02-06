using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetAllConsumptionPlaceCodes.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.samat.ConsumptionPlaceCodeVO")]
    public class ConsumptionPlaceCodeVO : GeneralVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "centralBankCode")]
        public string CentralBankCode { get; set; }
    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.samat.ConsumptionPlaceCodeVO")]
        public List<ConsumptionPlaceCodeVO> ConsumptionPlaceCodeVO { get; set; }
    }

}
