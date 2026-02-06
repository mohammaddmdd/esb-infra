using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.CCA.FailedGrantLoan.Models
{
    public partial class ResponseModel
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("isSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("rsCode")]
        public string RsCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("errors")]
        public List<string> Errors { get; set; }
    }

    public partial class Data
    {
        [JsonProperty("requestDetails")]
        public RequestDetail[] RequestDetails { get; set; }
    }

    public partial class RequestDetail
    {
        [JsonProperty("customerNumber")]
        public string CustomerNumber { get; set; }

        [JsonProperty("economicalSectionCode")]
        public string EconomicalSectionCode { get; set; }

        [JsonProperty("duration")]
        public string Duration { get; set; }

        [JsonProperty("amount")]
        public string Amount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("guarantor")]
        public string Guarantor { get; set; }

        [JsonProperty("guaranteePercent")]
        public string GuaranteePercent { get; set; }

        [JsonProperty("installmentCount")]
        public string InstallmentCount { get; set; }

        [JsonProperty("installmentPeriod")]
        public string InstallmentPeriod { get; set; }

        [JsonProperty("specialSanctionNumber")]
        public string SpecialSanctionNumber { get; set; }

        [JsonProperty("approvalReference")]
        public string ApprovalReference { get; set; }

        [JsonProperty("sanctionDuration")]
        public string SanctionDuration { get; set; }

        [JsonProperty("reasonTypeCode")]
        public string ReasonTypeCode { get; set; }

        [JsonProperty("resourceCode")]
        public string ResourceCode { get; set; }

        [JsonProperty("inquiryNumber")]
        public string InquiryNumber { get; set; }

        [JsonProperty("isicEconomicalSection")]
        public string IsicEconomicalSection { get; set; }

        [JsonProperty("grantConditionTitle")]
        public string GrantConditionTitle { get; set; }

        [JsonProperty("breakPeriod")]
        public string BreakPeriod { get; set; }

        [JsonProperty("grantDepositNumber")]
        public string GrantDepositNumber { get; set; }

        [JsonProperty("exceptionCode")]
        public string ExceptionCode { get; set; }

        [JsonProperty("lifeInsuranceTaxDepositNumber")]
        public string LifeInsuranceTaxDepositNumber { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("isicSubEconomicalSection")]
        public string IsicSubEconomicalSection { get; set; }

        [JsonProperty("preferedRate")]
        public string PreferedRate { get; set; }

        [JsonProperty("automaticInstallmentPaymentDeposit")]
        public string AutomaticInstallmentPaymentDeposit { get; set; }

        [JsonProperty("ruleDepositNumber")]
        public string RuleDepositNumber { get; set; }

        [JsonProperty("rate")]
        public string Rate { get; set; }

        [JsonProperty("bonusRate")]
        public string BonusRate { get; set; }

        [JsonProperty("loanFileDayDuration")]
        public string LoanFileDayDuration { get; set; }

        [JsonProperty("endDepositDate")]
        public string EndDepositDate { get; set; }

        [JsonProperty("location")]
        public string Location { get; set; }

        [JsonProperty("mainResource")]
        public string MainResource { get; set; }

        [JsonProperty("paymentResource")]
        public string PaymentResource { get; set; }

        [JsonProperty("vojoohType")]
        public string VojoohType { get; set; }

        [JsonProperty("assuranceSerial")]
        public string AssuranceSerial { get; set; }

        [JsonProperty("assuranceTypeCode")]
        public string AssuranceTypeCode { get; set; }

        [JsonProperty("assuranceTypeDescription")]
        public string AssuranceTypeDescription { get; set; }

        [JsonProperty("assuranceTypePercent")]
        public string AssuranceTypePercent { get; set; }

        [JsonProperty("assuranceUsedCost")]
        public string AssuranceUsedCost { get; set; }

        [JsonProperty("currentBranch")]
        public string CurrentBranch { get; set; }

    }
}
