using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.CCA.RequestBatchCreateLoanFile.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestTitle { get; set; }
        public string DepositorCustomerNumber { get; set; }
       
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LoanTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string UseType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsAutomaticInstallmentPayment { get; set; }
        [JsonProperty(Required = Required.Always)]
        public bool IsDoneAllInOneDay { get; set; }
        public string AssuranceTypeCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AssuranceAddMethod { get; set; }
        public string AssuranceAmountPercent { get; set; }
        public string LifeInsuranceCompanyCode { get; set; }
        public string GrantLoanDepositNumber { get; set; }
        public string DocDescriptionTransfer { get; set; }
        public string ResourcesReturnNumber { get; set; }
        public string MainResourcesNumber { get; set; }
        public bool? IsDefinedGranterBranch { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string GroupLoanType { get; set; }
        [JsonProperty(Required = Required.Always)]
        public List<RequestDetail> RequestDetails { get; set; }
    }

    public class RequestDetail
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string EconomicalSectionCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Duration { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Description { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string InstallmentCount { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InstallmentPeriod { get; set; }
        public List<string> Guarantor { get; set; }  
        public List<string> GuaranteePercent { get; set; }  
       
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SpecialSanctionNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ApprovalReference { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SanctionDuration { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReasonTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ResourceCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string GrantAmount { get; set; }
        public string InquiryNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IsicEconomicalSection { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IsicSubEconomicalSection { get; set; }
        public string PreferedRate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string GrantDepositNumber { get; set; }
        public string LifeInsuranceTaxDepositNumber { get; set; }
        public string Location { get; set; }
        public string GrantConditionTitle { get; set; }
        public string BreakPeriod { get; set; }
        public string AutomaticInstallmentPaymentDeposit { get; set; }
        public string RuleDepositNumber { get; set; }
        public string Rate { get; set; }
        public string BonusRate { get; set; }
        public string LoanFileDayDuration { get; set; }
        public string ExceptionCode { get; set; }
        public string EndDepositDate { get; set; }
        public string VojoohType { get; set; }
        public string MainResource { get; set; }
        public string PaymentResource { get; set; }
        public string AccountNumber { get; set; }
        public string AssuranceSerial { get; set; }
        public string AssuranceTypeCode { get; set; }
        public string AssuranceTypeDescription { get; set; }
        public string AssuranceTypePercent { get; set; }
        public string AssuranceUsedCost { get; set; }
        public string DepositNumber { get; set; }
        public string GrantEffectiveDate { get; set;}
        public string CurrentBranch { get; set; }
    }
}
