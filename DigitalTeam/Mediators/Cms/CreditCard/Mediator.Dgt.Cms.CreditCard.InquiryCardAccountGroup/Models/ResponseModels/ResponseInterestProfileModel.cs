using Newtonsoft.Json;

namespace Mediator.Dgt.Cms.CreditCard.InquiryCardAccountGroup.Models.ResponseModels
{
    public class ResponseInterestProfile
    {
        [JsonProperty("enabled")]
        public bool? Enabled { get; set; }

        [JsonProperty("creditInterestEnabled")]
        public bool? CreditInterestEnabled { get; set; }

        [JsonProperty("surchargeAndLtIntEnabled")]
        public bool? SurchargeAndLtIntEnabled { get; set; }

        [JsonProperty("desc")]
        public string Desc { get; set; }

        [JsonProperty("applyDate")]
        public string ApplyDate { get; set; }

        [JsonProperty("expirationDate")]
        public string ExpirationDate { get; set; }

        [JsonProperty("creditInterestFormulaStr")] 
        public string CreditInterestFormulaStr { get; set; }

        [JsonProperty("surchargeFormulaStr")]
        public string SurchargeFormulaStr { get; set; }

        [JsonProperty("interestOverCredit")]
        public bool? InterestOverCredit { get; set; }

        [JsonProperty("interestOverFee")]
        public bool? InterestOverFee { get; set; }

        [JsonProperty("interestOverCreditInterest")]
        public bool? InterestOverCreditInterest { get; set; }

        [JsonProperty("interestOverSurcharge")]
        public bool? InterestOverSurcharge { get; set; }

        [JsonProperty("interestRate")]
        public decimal? InterestRate { get; set; }

        [JsonProperty("endCalcCrInterestType")]
        public long? EndCalcCrInterestType { get; set; }

        [JsonProperty("endCalcCrInterestTypeStr")]
        public string EndCalcCrInterestTypeStr { get; set; }

        [JsonProperty("surchargeRate")]
        public decimal? SurchargeRate { get; set; }

        [JsonProperty("lateInterestRate")]
        public decimal? LateInterestRate { get; set; }

        [JsonProperty("aghdType")]
        public long? AghdType { get; set; }

        [JsonProperty("installmentOverCycleInterest")]
        public bool? InstallmentOverCycleInterest { get; set; }

        [JsonProperty("installmentOverDueInterest")]
        public bool? InstallmentOverDueInterest { get; set; }

        [JsonProperty("minInstallmentAmountStr")]
        public string MinInstallmentAmountStr { get; set; }

        [JsonProperty("minInstallmentAmount")]
        public decimal? MinInstallmentAmount { get; set; }

        [JsonProperty("installmentType")]
        public long? InstallmentType { get; set; }

        [JsonProperty("installmentTypeStr")]
        public string InstallmentTypeStr { get; set; }
        
        [JsonProperty("maxInstallmentCount")]
        public long? MaxInstallmentCount { get; set; }

        [JsonProperty("maxInstallmentCountStr")]
        public string MaxInstallmentCountStr { get; set; }

        [JsonProperty("firstInstallmentCycleCnt")]
        public long? FirstInstallmentCycleCnt { get; set; }

        [JsonProperty("firstInstallmentCycleCntStr")]
        public string FirstInstallmentCycleCntStr { get; set; }

        [JsonProperty("code")]
        public long? Code { get; set; }
    }
}
