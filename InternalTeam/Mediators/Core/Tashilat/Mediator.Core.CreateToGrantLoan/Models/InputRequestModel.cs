using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.CreateToGrantLoan.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int CustomerNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LoanTypeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string EconomicalSectionCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int Duration { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Description { get; set; }
        public List<int> Guarantor { get; set; }
        public List<int> GuaranteePercent { get; set; }
        public int? InstallmentCount { get; set; }
        public int? InstallmentPeriod { get; set; }
        public List<long> PeriodAmount { get; set; }
        public List<int> PeriodInterest { get; set; }
        public List<string> PeriodDate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string SpecialSanctionNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string ApprovalReference { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int SanctionDuration { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string ReasonTypeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public string ResourceCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;WhiteList(IRR)")]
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
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string IsicEconomicalSection { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IsicSubEconomicalSection { get; set; }
        public string GrantConditionTitle { get; set; }
        public string AccountNumber { get; set; }
        public int? BreakPeriod { get; set; }
        public int? PreferedRate { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ManualId { get; set; }
        public string GrantDepositNumber { get; set; }
        public string DepositNumber { get; set; }
        public string RuleDepositNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Rate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string BonusRate { get; set; }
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
        public List<string> PeriodIncomeAmount { get; set; }
        public List<string> PeriodIncomeIndex { get; set; }
        public List<string> IncomeInstallmentCount { get; set; }
        public List<string> IncomeRate { get; set; }
        public List<string> NonCashIncomeAmount { get; set; }
        public string InsureCompanyDepositNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string PeriodGovernmentInterest { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ContractTypeCode { get; set; }
        public string SubsidyDepositNumber { get; set; }
        public string SecondaryTypeCode { get; set; }
        public string SectionCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string BreakPeriodToMonth { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string GovernmentLoanInterestRate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerLoanInterestRate { get; set; }
        public string Iban { get; set; }
        public string MainResource { get; set; }
        public string PaymentResource { get; set; }
        public string VojoohType { get; set; }
        public bool? EmptyGrantDepositNumber { get; set; }
        public string StepName { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CurrentBranch { get; set; }

        public string ConsumptionEconomicalSectionCode { get; set; }
        public string LoanFileNumber { get; set; }
        public string RequestNumberForSamat { get; set; }
    }

    public class InstallmentTable
    {
        public long PeriodAmount { get; set; }
        public int PeriodInterest { get; set; }
        public string PeriodDate { get; set; }
    }
}