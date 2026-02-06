using Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Modesl.EndPointResponse;
using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseLoanContractSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("creationDate")]
        public long? CreationDate { get; set; }
        [JsonProperty("guarantor")]
        public string Guarantor { get; set; }
        [JsonProperty("planList")]
        public List<ResponsePlan> PlanList { get; set; }//Oh Oh
        [JsonProperty("grantor")]
        public ResponseGrantor Grantor { get; set; }
        [JsonProperty("commissionRate")]
        public decimal? CommissionRate { get; set; }
        [JsonProperty("guaranteedRate")]
        public decimal? GuaranteedRate { get; set; }
        [JsonProperty("assuranceCreditUseRate")]
        public decimal? AssuranceCreditUseRate { get; set; }
        [JsonProperty("versionNumber")]
        public string VersionNumber { get; set; }
        [JsonProperty("lastVersion")]
        public bool? LastVersion { get; set; }
        [JsonProperty("allBusinessesPermitted")]
        public bool? AllBusinessesPermitted { get; set; }
        [JsonProperty("allProductsPermitted")]
        public bool? AllProductsPermitted { get; set; }
        [JsonProperty("allTerminalPermitted")]
        public bool? AllTerminalPermitted { get; set; }
        [JsonProperty("permittedBusinessList")]
        public List<ResponseBusiness> PermittedBusinessList { get; set; }
        [JsonProperty("permittedProductList")]
        public List<ResponseProductShortSrv> PermittedProductList { get; set; }
        [JsonProperty("permittedContactTypeList")]
        public List<ResponseContact> PermittedContactTypeList { get; set; }
        [JsonProperty("permittedTerminalList")]
        public List<ResponseShaparakTerminal> PermittedTerminalList { get; set; }
        [JsonProperty("loanGrantorCeiling")]
        public decimal? LoanGrantorCeiling { get; set; }
        [JsonProperty("maxBreathingPeriodType")]
        public string MaxBreathingPeriodType { get; set; }
        [JsonProperty("maxBreathingPeriodCount")]
        public long? MaxBreathingPeriodCount { get; set; }
        [JsonProperty("defaultPlan")]
        public ResponsePlan DefaultPlan { get; set; }//Oh Oh defaultPlan on Req
        [JsonProperty("endDate")]
        public long? EndDate { get; set; }
        [JsonProperty("ownerUser")]
        public ResponseDestUser OwnerUser { get; set; }
        [JsonProperty("inquiryNeededList")]
        public List<string> InquiryNeededList { get; set; }
        [JsonProperty("inquiryPriorities")]
        public List<long?> InquiryPriorities { get; set; }
        [JsonProperty("autoPayInstallment")]
        public bool? AutoPayInstallment { get; set; }
        [JsonProperty("subscriptionVerificationNeeded")]
        public bool? SubscriptionVerificationNeeded { get; set; }
        [JsonProperty("rotativeCredit")]
        public bool? RotativeCredit { get; set; }
        [JsonProperty("cardContractInfoSrv")]
        public ResponseCardContractInfoSrv cardContractInfoSrv { get; set; }
        [JsonProperty("prepaidRate")]
        public decimal? PrepaidRate { get; set; }
        [JsonProperty("registerInBank")]
        public bool? RegisterInBank { get; set; }
        [JsonProperty("RegisterInBankDuration")]
        public long? RegisterInBankDuration { get; set; }
        [JsonProperty("bankDetailInfoSrv")]
        public ResponseBankDetailInfo BankDetailInfoSrv { get; set; }
        [JsonProperty("partialInstallmentPayment")]
        public bool? PartialInstallmentPayment { get; set; }
        [JsonProperty("extendInfo")]
        public ResponseExtendsInfo ExtendInfo { get; set; }
        [JsonProperty("grantorSupplyAmount")]
        public decimal? GrantorSupplyAmount { get; set; }
        [JsonProperty("linkForSendInSms")]
        public string LinkForSendInSms { get; set; }
        [JsonProperty("subscriptionFeeAccountNumber")]
        public string SubscriptionFeeAccountNumber { get; set; }
        [JsonProperty("commissionAccountNumber")]
        public string CommissionAccountNumber { get; set; }
        [JsonProperty("commissionPayTime")]
        public string CommissionPayTime { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("uniqueId")]
        public string UniqueId { get; set; }
        [JsonProperty("creator")]
        public ResponseCreator Creator { get; set; }
        [JsonProperty("active")]
        public bool? Active { get; set; }
        [JsonProperty("parentContract")]
        public ResponseContract ParentContract { get; set; }
        [JsonProperty("subContract")]
        public List<ResponseContract> SubContract { get; set; }
        [JsonProperty("contractSubscriptionFee")]
        public decimal? ContractSubscriptionFee { get; set; }
        [JsonProperty("minAcceptableRank")]
        public long? MinAcceptableRank { get; set; }
    }
}
