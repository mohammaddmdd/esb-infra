using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.PenaltyRemissionAfterSettleDate.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.PenaltyRemissionAfterSettleDateVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "penaltyRemissionAmount")]
        public string PenaltyRemissionAmount { get; set; }
    }
}
