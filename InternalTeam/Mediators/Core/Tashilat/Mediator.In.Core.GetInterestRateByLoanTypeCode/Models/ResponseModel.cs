using System.Xml.Serialization;

namespace Mediator.In.Core.GetInterestRateByLoanTypeCode.Models
{


    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionNameAndInterestRateVO")]
    public class GrantConditionNameAndInterestRateVO
    {
        [XmlElement(ElementName = "interestRate")]
        public string InterestRate { get; set; }
        [XmlElement(ElementName = "title")]
        public string Title { get; set; }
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
        [XmlElement(ElementName = "requestId")]
        public string RequestId { get; set; }
    }

    [XmlRoot(ElementName = "grantConditionNameAndInterestRateVOS")]
    public class GrantConditionNameAndInterestRateVOS
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionNameAndInterestRateVO")]
        public List<GrantConditionNameAndInterestRateVO> GrantConditionNameAndInterestRateVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO")]
    public class ResponseModel
    {
        [XmlElement(ElementName = "contractTypeDepositsVOs")]
        public string ContractTypeDepositsVOs { get; set; }
        [XmlElement(ElementName = "grantConditionNameAndInterestRateVOS")]
        public GrantConditionNameAndInterestRateVOS GrantConditionNameAndInterestRateVOS { get; set; }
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
