using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;


namespace Mediator.In.Core.CancelTransferScore.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.CancelTransferScoreVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "usecaseName")]
        public string UsecaseName { get; set; }
        [XmlElement(ElementName = "identifier")]
        public string Identifier { get; set; }
        [XmlElement(ElementName = "message")]
        public string Message { get; set; }
        [XmlElement(ElementName = "amount")]
        public string Amount { get; set; }
    }
}