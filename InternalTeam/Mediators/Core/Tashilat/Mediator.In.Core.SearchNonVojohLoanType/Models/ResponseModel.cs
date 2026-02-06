using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchNonVojohLoanType.Models
{
    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO")]
    public class GrantConditionVO
    {
        [XmlElement(ElementName = "minimumAmount")]
        public string MinimumAmount { get; set; }

        [XmlElement(ElementName = "maximumAmount")]
        public string MaximumAmount { get; set; }

        [XmlElement(ElementName = "minimumContractDuration")]
        public string MinimumContractDuration { get; set; }

        [XmlElement(ElementName = "maximumContractDuration")]
        public string MaximumContractDuration { get; set; }

        [XmlElement(ElementName = "neededAssurancePercent")]
        public string NeededAssurancePercent { get; set; }

        [XmlElement(ElementName = "economicalSection")]
        public string EconomicalSection { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
        [XmlElement(ElementName = "grantType")]
        public string GrantType { get; set; }
        [XmlElement(ElementName = "paymentType")]
        public string PaymentType { get; set; }
    }

    [XmlRoot(ElementName = "grantConditionVOS")]
    public class GrantConditionVOS
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO")]
        public List<GrantConditionVO> GrantConditionVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO")]
    public class LoanTypeVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }

        [XmlElement(ElementName = "description")]
        public string Description { get; set; }

        [XmlElement(ElementName = "grantConditionVOS")]
        public GrantConditionVOS GrantConditionVOS { get; set; }

        [XmlElement(ElementName = "hasGrantDeposit")]
        public bool HasGrantDeposit { get; set; }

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

    [XmlRoot(ElementName = "list")]
    public class List
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO")]
        public List<LoanTypeVO> LoanTypeVO { get; set; }
    }
}
