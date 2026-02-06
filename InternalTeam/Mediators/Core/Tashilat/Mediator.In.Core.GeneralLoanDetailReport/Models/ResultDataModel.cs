using Newtonsoft.Json;

namespace Mediator.In.Core.GeneralLoanDetailReport.Models
{
    public class ResultDataModel
    {
        public string Branch { get; set; }
        public string SuperVisionBranchCode { get; set; }
        public string Rate { get; set; }
        public string GovernmentRate { get; set; }
        public string PostponedInterestRate { get; set; }
        public string PenaltyBasedOnRealRate { get; set; }
        public string PreferredRate { get; set; }
        public string LoanType { get; set; }
        public string RespiteType { get; set; }
        public string LoanTypeCode { get; set; }
        public string EconomicalSectionName { get; set; }
        public string ISICEconomicalSection { get; set; }
        public string EconomicalSectionCode { get; set; }
        public string GrantType { get; set; }
        public string PaymentType { get; set; }
        public string FileStatus { get; set; }
        public string ApprovedInstallmentPeriod { get; set; }
        public string DurationInDays { get; set; }
        public string InstallmentCount { get; set; }
        public string ApprovedBreakPeriod { get; set; }
        public string DurationMonths { get; set; }
        public string ReasonType { get; set; }
        public string ResourceId { get; set; }
        public string PartitionerCount { get; set; }
        public string DefaultSanctionNumber { get; set; }
        public string ExtensionSanctionNumber { get; set; }
        public string Reference { get; set; }
        public string MainSanctionReasonType { get; set; }
        public string ExtendSanctionReasonType { get; set; }
        public string IsExtension { get; set; }
        public string InquiryNumber { get; set; }
        public string CredibilityRank { get; set; }
        public string RenewFileNumber { get; set; }
        public PaymentInAdvanceInformationModel PaymentInAdvanceInformation { get; set; }
        public LoanCustomerInformationModel LoanCustomerInformation { get; set; }
        public LoanAssuranceInformationModel LoanAssuranceInformation { get; set; }
        public LoanDateInformationModel LoanDateInformation { get; set; }
        public LoanAmountInformationModel LoanAmountInformation { get; set; }
        public LoanRemainInformationModel LoanRemainInformation { get; set; }

        public static ResultDataModel Create(ResponseModel responseModel)
        {
            if (responseModel == null)
            {
                return null;
            }

            return new ResultDataModel
            {
                Branch = responseModel.LoanBaseInformationVO?.Branch,
                SuperVisionBranchCode = responseModel.LoanBaseInformationVO?.SuperVisionBranchCode,
                Rate = responseModel.LoanBaseInformationVO?.Rate,
                GovernmentRate = responseModel.LoanBaseInformationVO?.GovernmentRate,
                PostponedInterestRate = responseModel.LoanBaseInformationVO?.PostponedInterestRate,
                PenaltyBasedOnRealRate = responseModel.LoanBaseInformationVO?.PenaltyBasedOnRealRate,
                PreferredRate = responseModel.LoanBaseInformationVO?.PreferredRate,
                LoanType = responseModel.LoanBaseInformationVO?.LoanType,
                RespiteType = responseModel.LoanBaseInformationVO?.RespiteType,
                LoanTypeCode = responseModel.LoanBaseInformationVO?.LoanTypeCode,
                EconomicalSectionName = responseModel.LoanBaseInformationVO?.EconomicalSectionName,
                ISICEconomicalSection = responseModel.LoanBaseInformationVO?.ISICEconomicalSection,
                EconomicalSectionCode = responseModel.LoanBaseInformationVO?.EconomicalSectionCode,
                GrantType = responseModel.LoanBaseInformationVO?.GrantType,
                PaymentType = responseModel.LoanBaseInformationVO?.PaymentType,
                FileStatus = responseModel.LoanBaseInformationVO?.FileStatus,
                ApprovedInstallmentPeriod = responseModel.LoanBaseInformationVO?.ApprovedInstallmentPeriod,
                DurationInDays = responseModel.LoanBaseInformationVO?.DurationInDays,
                InstallmentCount = responseModel.LoanBaseInformationVO?.InstallmentCount,
                ApprovedBreakPeriod = responseModel.LoanBaseInformationVO?.ApprovedBreakPeriod,
                DurationMonths = responseModel.LoanBaseInformationVO?.DurationMonths,
                ReasonType = responseModel.LoanBaseInformationVO?.ReasonType,
                ResourceId = responseModel.LoanBaseInformationVO?.ResourceId,
                PartitionerCount = responseModel.LoanBaseInformationVO?.PartitionerCount,
                DefaultSanctionNumber = responseModel.LoanBaseInformationVO?.DefaultSanctionNumber,
                ExtensionSanctionNumber = responseModel.LoanBaseInformationVO?.ExtensionSanctionNumber,
                Reference = responseModel.LoanBaseInformationVO?.Reference,
                MainSanctionReasonType = responseModel.LoanBaseInformationVO?.MainSanctionReasonType,
                ExtendSanctionReasonType = responseModel.LoanBaseInformationVO?.ExtendSanctionReasonType,
                IsExtension = responseModel.LoanBaseInformationVO?.IsExtension,
                InquiryNumber = responseModel.LoanBaseInformationVO?.InquiryNumber,
                CredibilityRank = responseModel.LoanBaseInformationVO?.CredibilityRank,
                RenewFileNumber = responseModel.LoanBaseInformationVO?.RenewFileNumber,
                PaymentInAdvanceInformation = new PaymentInAdvanceInformationModel
                {
                    PaymentInAdvanceTotalInterest = responseModel.LoanBaseInformationVO?.PaymentInAdvanceInformation?.PaymentInAdvanceTotalInterest,
                    PaymentInAdvanceAmount = responseModel.LoanBaseInformationVO?.PaymentInAdvanceInformation?.PaymentInAdvanceAmount,
                    PaymentInAdvanceReceiveInterestType = responseModel.LoanBaseInformationVO?.PaymentInAdvanceInformation?.PaymentInAdvanceReceiveInterestType,
                    PaymentInAdvanceInterestRate = responseModel.LoanBaseInformationVO?.PaymentInAdvanceInformation?.PaymentInAdvanceInterestRate,
                    PaymentInAdvanceDuration = responseModel.LoanBaseInformationVO?.PaymentInAdvanceInformation?.PaymentInAdvanceDuration,
                    PaymentInAdvanceDate = responseModel.LoanBaseInformationVO?.PaymentInAdvanceInformation?.PaymentInAdvanceDate,
                    DuePrepaymentDate = responseModel.LoanBaseInformationVO?.PaymentInAdvanceInformation?.DuePrepaymentDate,
                    PaymentInAdvancePreferredRate = responseModel.LoanBaseInformationVO?.PaymentInAdvanceInformation?.PaymentInAdvancePreferredRate,
                    PaymentInAdvanceSettleDate = responseModel.LoanBaseInformationVO?.PaymentInAdvanceInformation?.PaymentInAdvanceSettleDate,
                },
                LoanCustomerInformation = new LoanCustomerInformationModel
                {
                    CustomerNumber = responseModel.LoanCustomerInformationVO?.CustomerNo,
                    CustomerNationalCode = responseModel.LoanCustomerInformationVO?.CustomerNationalCode,
                    CustomerType = responseModel.LoanCustomerInformationVO?.CustomerType,
                    LegalType = responseModel.LoanCustomerInformationVO?.LegalType,
                    Group = responseModel.LoanCustomerInformationVO?.Group,
                },
                LoanAssuranceInformation = new LoanAssuranceInformationModel
                {
                    AssuranceAmount = responseModel.LoanAssuranceInformationVO?.AssuranceAmount,
                    AssuranceTypeInformation = new AssuranceTypeInformationModel
                    {
                        Assurance = responseModel.LoanAssuranceInformationVO?.AssuranceTypeInformationVO?.Assurance,
                        AssuranceType = responseModel.LoanAssuranceInformationVO?.AssuranceTypeInformationVO?.AssuranceType,
                        AssurancePrice = responseModel.LoanAssuranceInformationVO?.AssuranceTypeInformationVO?.AssurancePrice,
                        UsedCostRial = responseModel.LoanAssuranceInformationVO?.AssuranceTypeInformationVO?.UsedCostRial,
                        UsedCost = responseModel.LoanAssuranceInformationVO?.AssuranceTypeInformationVO?.UsedCost,
                        ExchangeRate = responseModel.LoanAssuranceInformationVO?.AssuranceTypeInformationVO?.ExchangeRate,
                        AssuranceCurrency = responseModel.LoanAssuranceInformationVO?.AssuranceTypeInformationVO?.AssuranceCurrency,
                    }
                },
                LoanDateInformation = new LoanDateInformationModel
                {
                    ReqDate = responseModel.LoanDateInformationVO?.ReqDate,
                    GrantDate = responseModel.LoanDateInformationVO?.GrantDate,
                    RealGrantDate = responseModel.LoanDateInformationVO?.RealGrantDate,
                    EndDate = responseModel.LoanDateInformationVO?.EndDate,
                    SettleDate = responseModel.LoanDateInformationVO?.SettleDate,
                },
                LoanAmountInformation = new LoanAmountInformationModel
                {
                    ApprovedAmount = responseModel.LoanAmountInformationVO?.ApprovedAmount,
                    PrepaymentAmount = responseModel.LoanAmountInformationVO?.PrepaymentAmount,
                    TotalInterestAmount = responseModel.LoanAmountInformationVO?.TotalInterestAmount,
                    FirstInstallmentAmount = responseModel.LoanAmountInformationVO?.FirstInstallmentAmount,
                    LastInstallmentAmount = responseModel.LoanAmountInformationVO?.LastInstallmentAmount,
                    Granted = responseModel.LoanAmountInformationVO?.Granted,
                    NoneCashAmount = responseModel.LoanAmountInformationVO?.NoneCashAmount,
                    CashAmount = responseModel.LoanAmountInformationVO?.CashAmount,
                    CommitmentAmount = responseModel.LoanAmountInformationVO?.CommitmentAmount,
                },
                LoanRemainInformation = new LoanRemainInformationModel
                {
                    MainRemain = responseModel.LoanRemainInformationVO?.MainRemain,
                    InterestAmount = responseModel.LoanRemainInformationVO?.InterestAmount,
                    RemainInterestAfterDateAmount = responseModel.LoanRemainInformationVO?.RemainInterestAfterDateAmount,
                    MainAmount = responseModel.LoanRemainInformationVO?.MainAmount,
                    RemainingInterest = responseModel.LoanRemainInformationVO?.RemainingInterest,
                    OncomingInterest = responseModel.LoanRemainInformationVO?.OncomingInterest,
                    CommitmentInterestAccountAmount = responseModel.LoanRemainInformationVO?.CommitmentInterestAccountAmount,
                    RemainingCommitmentPenalty = responseModel.LoanRemainInformationVO?.RemainingCommitmentPenalty,
                    LoanAmountNow = responseModel.LoanRemainInformationVO?.LoanAmountNow,
                    LoanAmountEndWithInstallment = responseModel.LoanRemainInformationVO?.LoanAmountEndWithInstallment,
                    LoanAmountEndWithoutInstallment = responseModel.LoanRemainInformationVO?.LoanAmountEndWithoutInstallment,
                    DiscountAmount = responseModel.LoanRemainInformationVO?.DiscountAmount,
                    AfterDeliveryAccountAmount = responseModel.LoanRemainInformationVO?.AfterDeliveryAccountAmount,
                    AfterDeliveryRemainInterestAmount = responseModel.LoanRemainInformationVO?.AfterDeliveryRemainInterestAmount,
                    AfterDeliveryRemainMainAmount = responseModel.LoanRemainInformationVO?.AfterDeliveryRemainMainAmount,
                    OveruseAccountAmount = responseModel.LoanRemainInformationVO?.OveruseAccountAmount,
                    OveruseRemainInterestAmount = responseModel.LoanRemainInformationVO?.OveruseRemainInterestAmount,
                    OveruseRemainMainAmount = responseModel.LoanRemainInformationVO?.OveruseRemainMainAmount,
                    PostponedAccountAmount = responseModel.LoanRemainInformationVO?.PostponedAccountAmount,
                    PostponedRemainInterestAmount = responseModel.LoanRemainInformationVO?.PostponedRemainInterestAmount,
                    PostponedRemainMainAmount = responseModel.LoanRemainInformationVO?.PostponedRemainMainAmount,
                    DoubtfulAccountAmount = responseModel.LoanRemainInformationVO?.DoubtfulAccountAmount,
                    DoubtfulRemainInterestAmount = responseModel.LoanRemainInformationVO?.DoubtfulRemainInterestAmount,
                    DoubtfulRemainMainAmount = responseModel.LoanRemainInformationVO?.DoubtfulRemainMainAmount,
                    PenaltyAfterDeliveryAmount = responseModel.LoanRemainInformationVO?.PenaltyAfterDeliveryAmount,
                    PenaltyOveruseAccountAmount = responseModel.LoanRemainInformationVO?.PenaltyOveruseAccountAmount,
                    PenaltyPostponedAccountAmount = responseModel.LoanRemainInformationVO?.PenaltyPostponedAccountAmount,
                    PenaltyDoubtfulAccountAmount = responseModel.LoanRemainInformationVO?.PenaltyDoubtfulAccountAmount,
                    Penalty = responseModel.LoanRemainInformationVO?.Penalty,
                    LoanPostponedInterestAmount = responseModel.LoanRemainInformationVO?.LoanPostponedInterestAmount,
                    CurrentPostponeInterestAmount = responseModel.LoanRemainInformationVO?.CurrentPostponeInterestAmount,
                    AfterDeliveryPostponedInterestAmount = responseModel.LoanRemainInformationVO?.AfterDeliveryPostponedInterestAmount,
                    OverusePostponeInterestAmount = responseModel.LoanRemainInformationVO?.OverusePostponeInterestAmount,
                    PostponePostponeInterestAmount = responseModel.LoanRemainInformationVO?.PostponePostponeInterestAmount,
                    DoubtfulPostponeInterestAmount = responseModel.LoanRemainInformationVO?.DoubtfulPostponeInterestAmount,
                    DemandPostponedInterestAmount = responseModel.LoanRemainInformationVO?.DemandPostponedInterestAmount,
                    DemandPenaltyAmount = responseModel.LoanRemainInformationVO?.DemandPenaltyAmount,
                    DemandFutureInterestAmount = responseModel.LoanRemainInformationVO?.DemandFutureInterestAmount,
                    InterestInAdvance = responseModel.LoanRemainInformationVO?.InterestInAdvance,
                    ReceiveRespitePenalty = responseModel.LoanRemainInformationVO?.ReceiveRespitePenalty,
                    RespitePenaltyAmount = responseModel.LoanRemainInformationVO?.RespitePenaltyAmount,
                    RemittedPenaltyAmount = responseModel.LoanRemainInformationVO?.RemittedPenaltyAmount,
                    PaidPenaltyAmount = responseModel.LoanRemainInformationVO?.PaidPenaltyAmount,
                    PaidInterestAmount = responseModel.LoanRemainInformationVO?.PaidInterestAmount,
                    CooperativeAccountRemaining = responseModel.LoanRemainInformationVO?.CooperativeAccountRemaining,
                },
            };
        }
    }

    public class PaymentInAdvanceInformationModel
    {
        public string PaymentInAdvanceTotalInterest { get; set; }
        public string PaymentInAdvanceAmount { get; set; }
        public string PaymentInAdvanceReceiveInterestType { get; set; }
        public string PaymentInAdvanceInterestRate { get; set; }
        public string PaymentInAdvanceDuration { get; set; }
        public string PaymentInAdvanceDate { get; set; }
        public string DuePrepaymentDate { get; set; }
        public string PaymentInAdvancePreferredRate { get; set; }
        public string PaymentInAdvanceSettleDate { get; set; }
    }

    public class LoanCustomerInformationModel
    {
        public string CustomerNumber { get; set; }
        public string CustomerNationalCode { get; set; }
        public string CustomerType { get; set; }
        public string LegalType { get; set; }
        public string Group { get; set; }
    }

    public class LoanAssuranceInformationModel
    {
        public string AssuranceAmount { get; set; }
        public AssuranceTypeInformationModel AssuranceTypeInformation { get; set; }
    }

    public class AssuranceTypeInformationModel
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string Assurance { get; set; }
        public string AssuranceType { get; set; }
        public string AssurancePrice { get; set; }
        public string UsedCostRial { get; set; }
        public string UsedCost { get; set; }
        public string ExchangeRate { get; set; }
        public string AssuranceCurrency { get; set; }
    }

    public class LoanDateInformationModel
    {
        public string ReqDate { get; set; }
        public string GrantDate { get; set; }
        public string RealGrantDate { get; set; }
        public string EndDate { get; set; }
        public string SettleDate { get; set; }
    }

    public class LoanAmountInformationModel
    {
        public string ApprovedAmount { get; set; }
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public string PrepaymentAmount { get; set; }
        public string TotalInterestAmount { get; set; }
        public string FirstInstallmentAmount { get; set; }
        public string LastInstallmentAmount { get; set; }
        public string Granted { get; set; }
        public string NoneCashAmount { get; set; }
        public string CashAmount { get; set; }
        public string CommitmentAmount { get; set; }
    }

    public class LoanRemainInformationModel
    {
        public string MainRemain { get; set; }
        public string InterestAmount { get; set; }
        public string RemainInterestAfterDateAmount { get; set; }
        public string MainAmount { get; set; }
        public string RemainingInterest { get; set; }
        public string OncomingInterest { get; set; }
        public string CommitmentInterestAccountAmount { get; set; }
        public string RemainingCommitmentPenalty { get; set; }
        public string LoanAmountNow { get; set; }
        public string LoanAmountEndWithInstallment { get; set; }
        public string LoanAmountEndWithoutInstallment { get; set; }
        public string DiscountAmount { get; set; }
        public string AfterDeliveryAccountAmount { get; set; }
        public string AfterDeliveryRemainInterestAmount { get; set; }
        public string AfterDeliveryRemainMainAmount { get; set; }
        public string OveruseAccountAmount { get; set; }
        public string OveruseRemainInterestAmount { get; set; }
        public string OveruseRemainMainAmount { get; set; }
        public string PostponedAccountAmount { get; set; }
        public string PostponedRemainInterestAmount { get; set; }
        public string PostponedRemainMainAmount { get; set; }
        public string DoubtfulAccountAmount { get; set; }
        public string DoubtfulRemainInterestAmount { get; set; }
        public string DoubtfulRemainMainAmount { get; set; }
        public string PenaltyAfterDeliveryAmount { get; set; }
        public string PenaltyOveruseAccountAmount { get; set; }
        public string PenaltyPostponedAccountAmount { get; set; }
        public string PenaltyDoubtfulAccountAmount { get; set; }
        public string Penalty { get; set; }
        public string LoanPostponedInterestAmount { get; set; }
        public string CurrentPostponeInterestAmount { get; set; }
        public string AfterDeliveryPostponedInterestAmount { get; set; }
        public string OverusePostponeInterestAmount { get; set; }
        public string PostponePostponeInterestAmount { get; set; }
        public string DoubtfulPostponeInterestAmount { get; set; }
        public string DemandPostponedInterestAmount { get; set; }
        public string DemandPenaltyAmount { get; set; }
        public string DemandFutureInterestAmount { get; set; }
        public string InterestInAdvance { get; set; }
        public string ReceiveRespitePenalty { get; set; }
        public string RespitePenaltyAmount { get; set; }
        public string RemittedPenaltyAmount { get; set; }
        public string PaidPenaltyAmount { get; set; }
        public string PaidInterestAmount { get; set; }
        public string CooperativeAccountRemaining { get; set; }
    }
}
