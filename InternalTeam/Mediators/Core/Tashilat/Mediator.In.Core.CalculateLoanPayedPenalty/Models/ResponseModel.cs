using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.CalculateLoanPayedPenalty.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.LoanPayedPenaltyVO")]
    public class LoanPayedPenaltyVO : GeneralVO
    {
        [XmlElement(ElementName = "payedPenalty")]
        public string PayedPenalty { get; set; }
        [XmlElement(ElementName = "fileState")]
        public string FileState { get; set; }
    }
}
