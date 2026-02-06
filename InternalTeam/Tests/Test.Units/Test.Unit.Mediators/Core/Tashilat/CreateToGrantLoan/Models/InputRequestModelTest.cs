using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Tashilat.CreateToGrantLoan.Models
{
    public class InputRequestModelTest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string TransactionId { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int CustomerNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string LoanTypeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public string EconomicalSectionCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int Duration { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string Description { get; set; }
        public List<int> Guarantor { get; set; }
        public List<int> GuaranteePercent { get; set; }
        public int? InstallmentCount { get; set; }
        public int? InstallmentPeriod { get; set; }
        public List<long> PeriodAmount { get; set; }
        public List<int> PeriodInterest { get; set; }
        public List<string> PeriodDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string SpecialSanctionNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string ApprovalReference { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int SanctionDuration { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string ReasonTypeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public string ResourceCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string CurrencySwiftCode { get; set; }
        public string InquiryNumber { get; set; }
        public bool DontNeedInquiryNumber { get; set; }
        public List<string> AssuranceSerial { get; set; }
        public List<long> AssuranceUsedCost { get; set; }
        [JsonProperty(Required = Required.Always)]
        public long GrantAmount { get; set; }
        public string GrantEffectiveDate { get; set; }
        public bool? IsProgressive { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int UseType { get; set; }
        public int? ConsumptionPlaceCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string IsicEconomicalSection { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string IsicSubEconomicalSection { get; set; }
        public string GrantConditionTitle { get; set; }
        public string AccountNumber { get; set; }
        public int? BreakPeriod { get; set; }
        public int? PreferedRate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string ManualId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string GrantDepositNumber { get; set; }
        public string DepositNumber { get; set; }
        public string RuleDepositNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Rate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string BonusRate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string LoanFileDDuration { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string LoanFileDayDuration { get; set; }
        public string StartDepositDate { get; set; }
        public string EndDepositDate { get; set; }
        public string AssuranceTypeCode { get; set; }
        public string AssuranceTypeDescription { get; set; }
        public string AssuranceTypePercent { get; set; }
        public string InsureBankTopic { get; set; }
        public string InsureCompanyTopic { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string InsureBankShare { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string InsureCompanyShare { get; set; }
        public string Location { get; set; }
        public bool HasLifeInsurance { get; set; }
        public string LifeInsuranceCompanyCode { get; set; }
        public string LifeInsuranceTaxDepositNumber { get; set; }
        public string ExceptionCode { get; set; }
        public string BranchCode { get; set; }
        public List<string> PeriodIncomeAmount { get; set; }
        public List<string> PeriodIncomeIndex { get; set; }
        public List<string> IncomeInstallmentCount { get; set; }
        public List<string> IncomeRate { get; set; }
        public List<string> NonCashIncomeAmount { get; set; }
    }
    public class InstallmentTable
    {
        public long PeriodAmount { get; set; }
        public int PeriodInterest { get; set; }
        public string PeriodDate { get; set; }
    }
}
