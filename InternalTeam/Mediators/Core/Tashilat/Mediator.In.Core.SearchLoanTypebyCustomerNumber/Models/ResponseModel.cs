using Mediator.In.Core.SearchLoanTypebyCustomerNumber.Models;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Core.SearchLoanTypebyCustomerNumber.Models
{
    [XmlRoot(ElementName = "com.fanap.service.shared.serviceobjects.KeyValueDTO")]
    public class KeyValueDTO
    {
        [XmlElement(ElementName = "key")]
        public string Key { get; set; }
        [XmlElement(ElementName = "value")]
        public string Value { get; set; }
    }

    [XmlRoot(ElementName = "confirmTypes")]
    public class ConfirmTypes
    {
        [XmlElement(ElementName = "com.fanap.service.shared.serviceobjects.KeyValueDTO")]
        public List<KeyValueDTO> KeyValueDTO { get; set; }
    }

    [XmlRoot(ElementName = "assuranceType")]
    public class AssuranceType
    {
        [XmlElement(ElementName = "com.fanap.service.shared.serviceobjects.KeyValueDTO")]
        public List<KeyValueDTO> KeyValueDTO { get; set; }
    }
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
        [XmlElement(ElementName = "confirmTypes")]
        public ConfirmTypes ConfirmTypes { get; set; }
        [XmlElement(ElementName = "assuranceType")]
        public AssuranceType AssuranceType { get; set; }
    }

    [XmlRoot(ElementName = "grantConditionVOS")]
    public class GrantConditionVOS
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.uivo.loantype.GrantConditionVO")]
        public List<GrantConditionVO> GrantConditionVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.loantype.ContractTypeDepositsVO")]
    public class ContractTypeDepositsVO
    {
        [XmlElement(ElementName = "mainDepositNumber")]
        public string MainDepositNumber { get; set; }
        [XmlElement(ElementName = "MainBranchCode")]
        public string MainBranchCode { get; set; }
        [XmlElement(ElementName = "paymentMainDepositNumber")]
        public string PaymentMainDepositNumber { get; set; }
        [XmlElement(ElementName = "PaymentMainBranchCode")]
        public string PaymentMainBranchCode { get; set; }
        [XmlElement(ElementName = "contractTypeCode")]
        public string ContractTypeCode { get; set; }
        [XmlElement(ElementName = "contractTypeName")]
        public string ContractTypeName { get; set; }
        [XmlElement(ElementName = "contractTypeNumber")]
        public string ContractTypeNumber { get; set; }
    }

    [XmlRoot(ElementName = "contractTypeDepositsVOs")]
    public class ContractTypeDepositsVOs
    {
        [XmlElement(ElementName = "com.fanap.business.loan.valueobjects.uivo.loantype.ContractTypeDepositsVO")]
        public List<ContractTypeDepositsVO> ContractTypeDepositsVO { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.uivo.loantype.LoanTypeVO")]
    public class LoanTypeVO
    {
        [XmlElement(ElementName = "code")]
        public string Code { get; set; }
        [XmlElement(ElementName = "description")]
        public string Description { get; set; }
        [XmlElement(ElementName = "paymentMainDepositNumber")]
        public string PaymentMainDepositNumber { get; set; }
        [XmlElement(ElementName = "mainDepositNumber")]
        public string MainDepositNumber { get; set; }
        [XmlElement(ElementName = "grantConditionVOS")]
        public GrantConditionVOS GrantConditionVOS { get; set; }
        [XmlElement(ElementName = "hasGrantDeposit")]
        public bool HasGrantDeposit { get; set; }
        [XmlElement(ElementName = "MainBranchCode")]
        public string MainBranchCode { get; set; }
        [XmlElement(ElementName = "PaymentMainBranchCode")]
        public string PaymentMainBranchCode { get; set; }
        [XmlElement(ElementName = "contractTypeDepositsVOs")]
        public ContractTypeDepositsVOs ContractTypeDepositsVOs { get; set; }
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