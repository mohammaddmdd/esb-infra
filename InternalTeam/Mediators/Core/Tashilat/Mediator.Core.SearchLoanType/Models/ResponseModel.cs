using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.Core.SearchLoanType.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO")]
    public class LoanTypeVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }

        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.LoanTypeVO")]
    public class LoanTypeVO2
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }

        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
    }

    [XmlRoot(ElementName = "loanTypeVOs")]
    public class LoanTypeVOs
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.printtemplate.LoanTypeVO")]
        public List<LoanTypeVO> LoanTypeVO { get; set; }

        [XmlElement(ElementName = "com.fanap.business.shared.valueobjects.LoanTypeVO")]
        public List<LoanTypeVO2> LoanTypeVO2 { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.SearchLoanTypeVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "loanTypeVOs")]
        public LoanTypeVOs LoanTypeVOs { get; set; }
    }
}