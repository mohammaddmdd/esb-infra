using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.GetAllCustoms.Models
{

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.LoanCustomVO")]
    public class LoanCustomVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "name")]
        public string Name { get; set; }
        [XmlElement(ElementName = "id")]
        public string Id { get; set; }
    }

    [XmlRoot(ElementName = "loanCustomVOS")]
    public class LoanCustomVOS
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.LoanCustomVO")]
        public List<LoanCustomVO> LoanCustomVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.AllLoanCustomVO")]
    public class AllLoanCustomVO
    {
        [XmlElement(ElementName = "loanCustomVOS")]
        public LoanCustomVOS LoanCustomVOS { get; set; }
        [XmlElement(ElementName = "rsCode")]
        public string RsCode { get; set; }
        [XmlElement(ElementName = "transactionCode")]
        public string TransactionCode { get; set; }
        [XmlElement(ElementName = "otherValues")]
        public string OtherValues { get; set; }
        [XmlElement(ElementName = "errorMessage")]
        public string ErrorMessage { get; set; }
        [XmlElement(ElementName = "responseTimeMillis")]
        public string ResponseTimeMillis { get; set; }
        [XmlElement(ElementName = "requestDateTime")]
        public string RequestDateTime { get; set; }
        [XmlElement(ElementName = "responseDateTime")]
        public string ResponseDateTime { get; set; }
    }

}

