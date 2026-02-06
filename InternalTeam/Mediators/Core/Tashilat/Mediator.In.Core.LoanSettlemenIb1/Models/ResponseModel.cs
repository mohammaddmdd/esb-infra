using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.LoanSettlemenIb1.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
    public class SearchLoanFileVO : GeneralVO
    {
        [XmlElement(ElementName = "installmentVOs")]
        public string InstallmentVOs { get; set; }      
    }

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanFileVO")]
        public SearchLoanFileVO SearchLoanFileVO { get; set; }
    }
}
