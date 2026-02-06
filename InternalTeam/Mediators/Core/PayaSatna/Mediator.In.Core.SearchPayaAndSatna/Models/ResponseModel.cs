using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchPayaAndSatna.Models
{
    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.ACHSatnaRequestResultVO")]
    public class ACHSatnaRequestResultVO
    {
        [XmlElement(ElementName = "endToEndId")]
        public string EndToEndId { get; set; }

        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }

        [XmlElement(ElementName = "status")]
        public string Status { get; set; }

        [XmlElement(ElementName = "requestType")]
        public string RequestType { get; set; }

        [XmlElement(ElementName = "transactionId")]
        public string TransactionId { get; set; }
    }

    [XmlRoot(ElementName = "achSatnaRequestResultVOs")]
    public class AchSatnaRequestResultVOs
    {
        [XmlElement(ElementName = "com.fanap.business.ach.valueobjects.ACHSatnaRequestResultVO")]
        public List<ACHSatnaRequestResultVO> ACHSatnaRequestResultVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.ach.valueobjects.ACHSatnaRequestReturnResultVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "achSatnaRequestResultVOs")]
        public AchSatnaRequestResultVOs AchSatnaRequestResultVOs { get; set; }
    }
}