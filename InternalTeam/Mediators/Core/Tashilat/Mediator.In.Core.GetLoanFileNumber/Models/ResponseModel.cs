using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetLoanFileNumber.Models
{

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.LoanFileNumberVO")]
    public class ResponseModel: GeneralVO
    {
        [XmlElement(ElementName = "loanFileNumber")]
        public string LoanFileNumber { get; set; }
    }
}
