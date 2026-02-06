using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseCreditProfile
    {
        [JsonProperty("desc")]
        public string Desc { get; set; }

        [JsonProperty("creditLimit")]
        public decimal? CreditLimit { get; set; }

        [JsonProperty("dueInterval")]
        public long? DueInterval { get; set; }

        [JsonProperty("settlementStatementDueInterval")]
        public long? SettlementStatementDueInterval { get; set; }

        [JsonProperty("repairType")]
        public long? RepairType { get; set; }

        [JsonProperty("billingCycleType")]
        public long? BillingCycleType { get; set; }

        [JsonProperty("billingCycleCount")]
        public long? BillingCycleCount { get; set; }

        [JsonProperty("cardAccountLifeCycleType")]
        public long? CardAccountLifeCycleType { get; set; }

        [JsonProperty("cardAccountLifeCycleCount")]
        public long? CardAccountLifeCycleCount { get; set; }

        [JsonProperty("unusedDueIntervalCycleType")]
        public long? UnusedDueIntervalCycleType { get; set; }

        [JsonProperty("unusedDueIntervalCycleCount")]
        public long? UnusedDueIntervalCycleCount { get; set; }

        [JsonProperty("clearingDueIntervalCycleType")]
        public long? ClearingDueIntervalCycleType { get; set; }

        [JsonProperty("clearingDueIntervalCycleCount")]
        public long? ClearingDueIntervalCycleCount { get; set; }

        [JsonProperty("creditLimitMin")]
        public decimal? CreditLimitMin { get; set; }

        [JsonProperty("creditLimitMax")]
        public decimal? CreditLimitMax { get; set; }

        [JsonProperty("cardAccountLifeMaxCycleType")]
        public long? CardAccountLifeMaxCycleType { get; set; }

        [JsonProperty("cardAccountLifeMaxCycleCount")]
        public long? CardAccountLifeMaxCycleCount { get; set; }

        [JsonProperty("cardAccountLifeMinCycleType")]
        public long? CardAccountLifeMinCycleType { get; set; }

        [JsonProperty("cardAccountLifeMinCycleCount")]
        public long? CardAccountLifeMinCycleCount { get; set; }

        [JsonProperty("commitmentTopicCode")]
        public string CommitmentTopicCode { get; set; }

        [JsonProperty("entezamiTopicCode")]
        public string EntezamiTopicCode { get; set; }

        [JsonProperty("interestTopicCode")]
        public string InterestTopicCode { get; set; }

        [JsonProperty("isMaknaProfile")]
        public bool? IsMaknaProfile { get; set; }

        [JsonProperty("facAccCreationTimeType")]
        public long? FacAccCreationTimeType { get; set; }

        [JsonProperty("facilityAccountsMaxCount")]
        public long? FacilityAccountsMaxCount { get; set; }

        [JsonProperty("mainDebtorTopicCode")]
        public string MainDebtorTopicCode { get; set; }

        [JsonProperty("feeDebtorTopicCode")]
        public string FeeDebtorTopicCode { get; set; }

        [JsonProperty("interestDebtorTopicCode")]
        public string InterestDebtorTopicCode { get; set; }

        [JsonProperty("custCommitmentTopicCode")]
        public string CustCommitmentTopicCode { get; set; }

        [JsonProperty("suspendDebtorTopicCode")]
        public string SuspendDebtorTopicCode { get; set; }

        [JsonProperty("extraCreditTopicCode")]
        public string ExtraCreditTopicCode { get; set; }

        [JsonProperty("tarafeEntezamiTopicCode")]
        public string TarafeEntezamiTopicCode { get; set; }

        [JsonProperty("minGuaranteePercentage")]
        public long? MinGuaranteePercentage { get; set; }

        [JsonProperty("surchargeTopicCode")]
        public string SurchargeTopicCode { get; set; }

        [JsonProperty("surchargeDebtorTopicCode")]
        public string SurchargeDebtorTopicCode { get; set; }

        [JsonProperty("aghdType")]
        public long? AghdType { get; set; }

        [JsonProperty("facilityProfile")]
        public ResponseFacilityProfile FacilityProfile { get; set; }

        [JsonProperty("debitStates")]
        public List<ResponseDebitState> DebitStates { get; set; }

        [JsonProperty("minFacilityCreationAmt")]
        public decimal? MinFacilityCreationAmt { get; set; }

        [JsonProperty("lateInterestTopicCode")]
        public string LateInterestTopicCode { get; set; }

        [JsonProperty("lateInterestDebtorTopicCode")]
        public string LateInterestDebtorTopicCode { get; set; }

        [JsonProperty("creditGrantType")]
        public long? CreditGrantType { get; set; }

        [JsonProperty("creditGrantTypeStr")]
        public string CreditGrantTypeStr { get; set; }

        [JsonProperty("facilityInterestRateStr")]
        public string FacilityInterestRateStr { get; set; }

        [JsonProperty("facilityDurationStr")]
        public string FacilityDurationStr { get; set; }

        [JsonProperty("scorePercentageStr")]
        public string ScorePercentageStr { get; set; }

        [JsonProperty("propertiesOrPurchasedServicesTopicCode")]
        public string PropertiesOrPurchasedServicesTopicCode { get; set; }

        [JsonProperty("singleCreationProcesses")]
        public List<ResponseCreationProcess> SingleCreationProcesses { get; set; }

        [JsonProperty("batchCreationProcesses")]
        public List<ResponseCreationProcess> BatchCreationProcesses { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("usingMacnaCode")]
        public bool? UsingMacnaCode { get; set; }

        [JsonProperty("suspendInterestTopicCode")]
        public string SuspendInterestTopicCode { get; set; }

        [JsonProperty("susIntDebtorTopicCode")]
        public string SusIntDebtorTopicCode { get; set; }
    }
}
