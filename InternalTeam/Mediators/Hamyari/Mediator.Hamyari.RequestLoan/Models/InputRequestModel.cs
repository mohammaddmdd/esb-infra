using System.Collections.Generic;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Hamyari.RequestLoan.Models
{
    public interface IRequestBody { }
    public class InputRequestModel:IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public int GrantConditionTypeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int LoanScoreTypeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string CustomerNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string LoanTypeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string EconomicSectionTypeCode { get; set; }
        public string ResourceTypeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int ReasonId { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int Duration { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int BreakPeriod { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "Length(0:200)")]
        public string Description { get; set; }
        [JsonProperty(Required = Required.Always)]
        public bool LifeInsurance { get; set; }
        [JsonProperty(Required = Required.Always)]
        public bool DepositToOther { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int InstallmentCount { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int InstallmentPeriod { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string DepositNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string GrantDepositNumber { get; set; }
        public string RuleDepositNumber { get; set; }
        public double Rate { get; set; }
        public double BonusRate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ManualCode { get; set; }
        public double LoanWagePercent { get; set; }
        public double RequirementMoneyPercent { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ValidationCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ProjectCode { get; set; }
        public string CustomerNum { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "WhiteList(InternetBankPanel,EsbCustomerMobileBank,EsbCustomerPishkhan)")]
        public string PanelType { get; set; }
        public List<LoanThirdPartyDeposit> LoanThirdPartyDeposits { get; set; }
        public string ReferenceHamyarCode { get; set; }
        public string BankerCode { get; set; }
        public bool BankerAgent { get; set; }
        public string LetterId { get; set; }
    }

    public class LoanThirdPartyDeposit
    {
        public string DepositNumber { get; set; }
        public double SharePercent { get; set; }
    }
    public class LoanThirdPartyDepositHamyari
    {
        public string depositNumber { get; set; }
        public double sharePercent { get; set; }
    }
}
