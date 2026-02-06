using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseFacilityProfile
    {
        [JsonProperty("desc")]
        public string Desc { get; set; }

        [JsonProperty("topicCode")]
        public string TopicCode { get; set; }

        [JsonProperty("economicSecCode")]
        public string EconomicSecCode { get; set; }

        [JsonProperty("defaultInstallmentsCount")]
        public long? DefaultInstallmentsCount { get; set; }

        [JsonProperty("subEconomicSecCode")]
        public string SubEconomicSecCode { get; set; }

        [JsonProperty("aghdName")]
        public string AghdName { get; set; }

        [JsonProperty("approvalRef")]
        public string ApprovalRef { get; set; }

        [JsonProperty("aghdCode")]
        public string AghdCode { get; set; }

        [JsonProperty("installmentMinAmt")]
        public decimal? InstallmentMinAmt { get; set; }

        [JsonProperty("installmentMinAmtStr")]
        public string InstallmentMinAmtStr { get; set; }

        [JsonProperty("facilityOverCredit")]
        public bool? FacilityOverCredit { get; set; }

        [JsonProperty("facilityOverFee")]
        public bool? FacilityOverFee { get; set; }

        [JsonProperty("facilityOverCycleInterest")]
        public bool? FacilityOverCycleInterest { get; set; }

        [JsonProperty("facilityOverDueInterest")]
        public bool? FacilityOverDueInterest { get; set; }

        [JsonProperty("installmentPeriod")]
        public long? InstallmentPeriod { get; set; }

        [JsonProperty("firstInstallmentPeriod")]
        public long? FirstInstallmentPeriod { get; set; }

        [JsonProperty("paymentTopicCode")]
        public string PaymentTopicCode { get; set; }

        [JsonProperty("firstInstallmentPeriodCycleType")]
        public long? FirstInstallmentPeriodCycleType { get; set; }

        [JsonProperty("resourceCode")]
        public string ResourceCode { get; set; }

        [JsonProperty("reasonTypeCode")]
        public string ReasonTypeCode { get; set; }

        [JsonProperty("grantLoanEffectiveDateType")]
        public long? GrantLoanEffectiveDateType { get; set; }

        [JsonProperty("grantType")]
        public long? GrantType { get; set; }

        [JsonProperty("specialGrantInstallmentsCounts")]
        public List<long?> SpecialGrantInstallmentsCounts { get; set; }

        [JsonProperty("specialGrantInterestRates")]
        public List<decimal?> SpecialGrantInterestRates { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("facilityCreationType")]
        public long? FacilityCreationType { get; set; }

        [JsonProperty("facilityInterestRate")]
        public decimal? FacilityInterestRate { get; set; }

        [JsonProperty("facilityInterestFormulaStr")]
        public string FacilityInterestFormulaStr { get; set; }

        [JsonProperty("installmentInterestFormulaStr")]
        public string InstallmentInterestFormulaStr { get; set; }

        [JsonProperty("installmentFormulaStr")]
        public string InstallmentFormulaStr { get; set; }

        [JsonProperty("facilityInstallmentIntervalVOS")]
        public List<ResponseFacilityInstallmentInterval> FacilityInstallmentIntervalVos { get; set; }
    }
}
