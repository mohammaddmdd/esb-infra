using System;
using System.Xml.Serialization;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.TransferPayaAndSatnaRequest.Models
{
    [XmlRoot(ElementName = "achSatnaRequestResultVO")]
    public class AchSatnaRequestResultVO
    {
        [XmlElement(ElementName = "endToEndId")]
        public string EndToEndId { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.ACHSatnaRequestReturnVO")]
    public class ACHSatnaRequestReturnVO : GeneralVO
    {
        [XmlElement(ElementName = "achSatnaRequestResultVO")]
        public AchSatnaRequestResultVO AchSatnaRequestResultVO { get; set; }
    }
}