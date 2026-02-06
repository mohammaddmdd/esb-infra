using ServiceBus.ApiGateway.Core.Business.Mediator;
using System.Xml.Serialization;

namespace Mediator.In.Core.GeneralLoanDetailReport.Models
{
    [XmlRoot(ElementName = "paymentInAdvanceInformation")]
    public class PaymentInAdvanceInformation
    {
        [XmlElement(ElementName = "paymentInAdvanceTotalInterest")]
        public string PaymentInAdvanceTotalInterest { get; set; }
        [XmlElement(ElementName = "paymentInAdvanceAmount")]
        public string PaymentInAdvanceAmount { get; set; }
        [XmlElement(ElementName = "paymentInAdvanceReceiveInterestType")]
        public string PaymentInAdvanceReceiveInterestType { get; set; }
        [XmlElement(ElementName = "paymentInAdvanceInterestRate")]
        public string PaymentInAdvanceInterestRate { get; set; }
        [XmlElement(ElementName = "paymentInAdvanceDuration")]
        public string PaymentInAdvanceDuration { get; set; }
        [XmlElement(ElementName = "paymentInAdvanceDate")]
        public string PaymentInAdvanceDate { get; set; }
        [XmlElement(ElementName = "duePrepaymentDate")]
        public string DuePrepaymentDate { get; set; }
        [XmlElement(ElementName = "paymentInAdvancePreferredRate")]
        public string PaymentInAdvancePreferredRate { get; set; }
        [XmlElement(ElementName = "paymentInAdvanceSettleDate")]
        public string PaymentInAdvanceSettleDate { get; set; }
    }

    [XmlRoot(ElementName = "loanBaseInformationVO")]
    public class LoanBaseInformationVO
    {
        [XmlElement(ElementName = "branch")]
        public string Branch { get; set; }
        [XmlElement(ElementName = "superVisionBranchCode")]
        public string SuperVisionBranchCode { get; set; }
        [XmlElement(ElementName = "rate")]
        public string Rate { get; set; }
        [XmlElement(ElementName = "governmentRate")]
        public string GovernmentRate { get; set; }
        [XmlElement(ElementName = "postponedInterestRate")]
        public string PostponedInterestRate { get; set; }
        [XmlElement(ElementName = "penaltyBasedOnRealRate")]
        public string PenaltyBasedOnRealRate { get; set; }
        [XmlElement(ElementName = "preferredRate")]
        public string PreferredRate { get; set; }
        [XmlElement(ElementName = "loanType")]
        public string LoanType { get; set; }
        [XmlElement(ElementName = "respiteType")]
        public string RespiteType { get; set; }
        [XmlElement(ElementName = "loanTypeCode")]
        public string LoanTypeCode { get; set; }
        [XmlElement(ElementName = "economicalSectionName")]
        public string EconomicalSectionName { get; set; }
        [XmlElement(ElementName = "iSICEconomicalSection")]
        public string ISICEconomicalSection { get; set; }
        [XmlElement(ElementName = "economicalSectionCode")]
        public string EconomicalSectionCode { get; set; }
        [XmlElement(ElementName = "grantType")]
        public string GrantType { get; set; }
        [XmlElement(ElementName = "paymentType")]
        public string PaymentType { get; set; }
        [XmlElement(ElementName = "fileStatus")]
        public string FileStatus { get; set; }
        [XmlElement(ElementName = "approvedInstallmentPeriod")]
        public string ApprovedInstallmentPeriod { get; set; }
        [XmlElement(ElementName = "durationInDays")]
        public string DurationInDays { get; set; }
        [XmlElement(ElementName = "installmentCount")]
        public string InstallmentCount { get; set; }
        [XmlElement(ElementName = "approvedBreakPeriod")]
        public string ApprovedBreakPeriod { get; set; }
        [XmlElement(ElementName = "paymentInAdvanceInformation")]
        public PaymentInAdvanceInformation PaymentInAdvanceInformation { get; set; }
        [XmlElement(ElementName = "durationMonths")]
        public string DurationMonths { get; set; }
        [XmlElement(ElementName = "reasonType")]
        public string ReasonType { get; set; }
        [XmlElement(ElementName = "resourceId")]
        public string ResourceId { get; set; }
        [XmlElement(ElementName = "partitionerCount")]
        public string PartitionerCount { get; set; }
        [XmlElement(ElementName = "defaultSanctionNumber")]
        public string DefaultSanctionNumber { get; set; }
        [XmlElement(ElementName = "extensionSanctionNumber")]
        public string ExtensionSanctionNumber { get; set; }
        [XmlElement(ElementName = "reference")]
        public string Reference { get; set; }
        [XmlElement(ElementName = "mainSanctionReasonType")]
        public string MainSanctionReasonType { get; set; }
        [XmlElement(ElementName = "extendSanctionReasonType")]
        public string ExtendSanctionReasonType { get; set; }
        [XmlElement(ElementName = "isExtension")]
        public string IsExtension { get; set; }
        [XmlElement(ElementName = "inquiryNumber")]
        public string InquiryNumber { get; set; }
        [XmlElement(ElementName = "credibilityRank")]
        public string CredibilityRank { get; set; }
        [XmlElement(ElementName = "renewFileNumber")]
        public string RenewFileNumber { get; set; }
    }

    [XmlRoot(ElementName = "loanCustomerInformationVO")]
    public class LoanCustomerInformationVO
    {
        [XmlElement(ElementName = "customerNo")]
        public string CustomerNo { get; set; }
        [XmlElement(ElementName = "customerNationalCode")]
        public string CustomerNationalCode { get; set; }
        [XmlElement(ElementName = "customerType")]
        public string CustomerType { get; set; }
        [XmlElement(ElementName = "legalType")]
        public string LegalType { get; set; }
        [XmlElement(ElementName = "group")]
        public string Group { get; set; }
    }

    [XmlRoot(ElementName = "loanDateInformationVO")]
    public class LoanDateInformationVO
    {
        [XmlElement(ElementName = "reqDate")]
        public string ReqDate { get; set; }
        [XmlElement(ElementName = "grantDate")]
        public string GrantDate { get; set; }
        [XmlElement(ElementName = "realGrantDate")]
        public string RealGrantDate { get; set; }
        [XmlElement(ElementName = "endDate")]
        public string EndDate { get; set; }
        [XmlElement(ElementName = "settleDate")]
        public string SettleDate { get; set; }
    }

    [XmlRoot(ElementName = "assuranceTypeInformationVO")]
    public class AssuranceTypeInformationVO
    {
        [XmlElement(ElementName = "assurance")]
        public string Assurance { get; set; }
        [XmlElement(ElementName = "assuranceType")]
        public string AssuranceType { get; set; }
        [XmlElement(ElementName = "assurancePrice")]
        public string AssurancePrice { get; set; }
        [XmlElement(ElementName = "usedCostRial")]
        public string UsedCostRial { get; set; }
        [XmlElement(ElementName = "usedCost")]
        public string UsedCost { get; set; }
        [XmlElement(ElementName = "exchangeRate")]
        public string ExchangeRate { get; set; }
        [XmlElement(ElementName = "assuranceCurrency")]
        public string AssuranceCurrency { get; set; }
    }

    [XmlRoot(ElementName = "loanAssuranceInformationVO")]
    public class LoanAssuranceInformationVO
    {
        [XmlElement(ElementName = "assuranceAmount")]
        public string AssuranceAmount { get; set; }
        [XmlElement(ElementName = "assuranceTypeInformationVO")]
        public AssuranceTypeInformationVO AssuranceTypeInformationVO { get; set; }
    }

    [XmlRoot(ElementName = "loanAmountInformationVO")]
    public class LoanAmountInformationVO
    {
        [XmlElement(ElementName = "approvedAmount")]
        public string ApprovedAmount { get; set; }
        [XmlElement(ElementName = "prepaymentAmount")]
        public string PrepaymentAmount { get; set; }
        [XmlElement(ElementName = "totalInterestAmount")]
        public string TotalInterestAmount { get; set; }
        [XmlElement(ElementName = "firstInstallmentAmount")]
        public string FirstInstallmentAmount { get; set; }
        [XmlElement(ElementName = "lastInstallmentAmount")]
        public string LastInstallmentAmount { get; set; }
        [XmlElement(ElementName = "granted")]
        public string Granted { get; set; }
        [XmlElement(ElementName = "noneCashAmount")]
        public string NoneCashAmount { get; set; }
        [XmlElement(ElementName = "CashAmount")]
        public string CashAmount { get; set; }
        [XmlElement(ElementName = "commitmentAmount")]
        public string CommitmentAmount { get; set; }
    }

    [XmlRoot(ElementName = "loanRemainInformationVO")]
    public class LoanRemainInformationVO
    {
        [XmlElement(ElementName = "mainRemain")]
        public string MainRemain { get; set; }
        [XmlElement(ElementName = "interestAmount")]
        public string InterestAmount { get; set; }
        [XmlElement(ElementName = "remainInterestAfterDateAmount")]
        public string RemainInterestAfterDateAmount { get; set; }
        [XmlElement(ElementName = "mainAmount")]
        public string MainAmount { get; set; }
        [XmlElement(ElementName = "remainingInterest")]
        public string RemainingInterest { get; set; }
        [XmlElement(ElementName = "oncomingInterest")]
        public string OncomingInterest { get; set; }
        [XmlElement(ElementName = "commitmentInterestAccountAmount")]
        public string CommitmentInterestAccountAmount { get; set; }
        [XmlElement(ElementName = "remainingCommitmentPenalty")]
        public string RemainingCommitmentPenalty { get; set; }
        [XmlElement(ElementName = "loanAmountNow")]
        public string LoanAmountNow { get; set; }
        [XmlElement(ElementName = "loanAmountEndWithInstallment")]
        public string LoanAmountEndWithInstallment { get; set; }
        [XmlElement(ElementName = "loanAmountEndWithoutInstallment")]
        public string LoanAmountEndWithoutInstallment { get; set; }
        [XmlElement(ElementName = "discountAmount")]
        public string DiscountAmount { get; set; }
        [XmlElement(ElementName = "afterDeliveryAccountAmount")]
        public string AfterDeliveryAccountAmount { get; set; }
        [XmlElement(ElementName = "afterDeliveryRemainInterestAmount")]
        public string AfterDeliveryRemainInterestAmount { get; set; }
        [XmlElement(ElementName = "afterDeliveryRemainMainAmount")]
        public string AfterDeliveryRemainMainAmount { get; set; }
        [XmlElement(ElementName = "overuseAccountAmount")]
        public string OveruseAccountAmount { get; set; }
        [XmlElement(ElementName = "overuseRemainInterestAmount")]
        public string OveruseRemainInterestAmount { get; set; }
        [XmlElement(ElementName = "overuseRemainMainAmount")]
        public string OveruseRemainMainAmount { get; set; }
        [XmlElement(ElementName = "postponedAccountAmount")]
        public string PostponedAccountAmount { get; set; }
        [XmlElement(ElementName = "postponedRemainInterestAmount")]
        public string PostponedRemainInterestAmount { get; set; }
        [XmlElement(ElementName = "postponedRemainMainAmount")]
        public string PostponedRemainMainAmount { get; set; }
        [XmlElement(ElementName = "doubtfulAccountAmount")]
        public string DoubtfulAccountAmount { get; set; }
        [XmlElement(ElementName = "doubtfulRemainInterestAmount")]
        public string DoubtfulRemainInterestAmount { get; set; }
        [XmlElement(ElementName = "doubtfulRemainMainAmount")]
        public string DoubtfulRemainMainAmount { get; set; }
        [XmlElement(ElementName = "penaltyAfterDeliveryAmount")]
        public string PenaltyAfterDeliveryAmount { get; set; }
        [XmlElement(ElementName = "penaltyOveruseAccountAmount")]
        public string PenaltyOveruseAccountAmount { get; set; }
        [XmlElement(ElementName = "penaltyPostponedAccountAmount")]
        public string PenaltyPostponedAccountAmount { get; set; }
        [XmlElement(ElementName = "penaltyDoubtfulAccountAmount")]
        public string PenaltyDoubtfulAccountAmount { get; set; }
        [XmlElement(ElementName = "penalty")]
        public string Penalty { get; set; }
        [XmlElement(ElementName = "loanPostponedInterestAmount")]
        public string LoanPostponedInterestAmount { get; set; }
        [XmlElement(ElementName = "currentPostponeInterestAmount")]
        public string CurrentPostponeInterestAmount { get; set; }
        [XmlElement(ElementName = "afterDeliveryPostponedInterestAmount")]
        public string AfterDeliveryPostponedInterestAmount { get; set; }
        [XmlElement(ElementName = "overusePostponeInterestAmount")]
        public string OverusePostponeInterestAmount { get; set; }
        [XmlElement(ElementName = "postponePostponeInterestAmount")]
        public string PostponePostponeInterestAmount { get; set; }
        [XmlElement(ElementName = "doubtfulPostponeInterestAmount")]
        public string DoubtfulPostponeInterestAmount { get; set; }
        [XmlElement(ElementName = "demandPostponedInterestAmount")]
        public string DemandPostponedInterestAmount { get; set; }
        [XmlElement(ElementName = "demandPenaltyAmount")]
        public string DemandPenaltyAmount { get; set; }
        [XmlElement(ElementName = "demandFutureInterestAmount")]
        public string DemandFutureInterestAmount { get; set; }
        [XmlElement(ElementName = "interestInAdvance")]
        public string InterestInAdvance { get; set; }
        [XmlElement(ElementName = "receiveRespitePenalty")]
        public string ReceiveRespitePenalty { get; set; }
        [XmlElement(ElementName = "respitePenaltyAmount")]
        public string RespitePenaltyAmount { get; set; }
        [XmlElement(ElementName = "remittedPenaltyAmount")]
        public string RemittedPenaltyAmount { get; set; }
        [XmlElement(ElementName = "paidPenaltyAmount")]
        public string PaidPenaltyAmount { get; set; }
        [XmlElement(ElementName = "paidInterestAmount")]
        public string PaidInterestAmount { get; set; }
        [XmlElement(ElementName = "cooperativeAccountRemaining")]
        public string CooperativeAccountRemaining { get; set; }
    }

    [XmlRoot(ElementName = "com.fanap.business.loan.valueobjects.GeneralLoanDetailVO")]
    public class ResponseModel : GeneralVO
    {
        [XmlElement(ElementName = "fileNumber")]
        public string FileNumber { get; set; }
        [XmlElement(ElementName = "loanBaseInformationVO")]
        public LoanBaseInformationVO LoanBaseInformationVO { get; set; }
        [XmlElement(ElementName = "loanCustomerInformationVO")]
        public LoanCustomerInformationVO LoanCustomerInformationVO { get; set; }
        [XmlElement(ElementName = "loanDateInformationVO")]
        public LoanDateInformationVO LoanDateInformationVO { get; set; }
        [XmlElement(ElementName = "loanAssuranceInformationVO")]
        public LoanAssuranceInformationVO LoanAssuranceInformationVO { get; set; }
        [XmlElement(ElementName = "loanAmountInformationVO")]
        public LoanAmountInformationVO LoanAmountInformationVO { get; set; }
        [XmlElement(ElementName = "loanRemainInformationVO")]
        public LoanRemainInformationVO LoanRemainInformationVO { get; set; }
    }
}
