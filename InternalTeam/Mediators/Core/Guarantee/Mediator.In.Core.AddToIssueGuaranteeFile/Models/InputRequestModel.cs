using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.AddToIssueGuaranteeFile.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DemandIdentifier { get; set; }

        public string CustomId { get; set; }

        public string Step { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string BranchSwiftCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string MainCustomerNumber { get; set; }
        public List<string> CustomerNumbers { get; set; }
        public List<Guarantor> Guarantors { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string GuaranteeTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CurrencySwiftCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long EconomicalSectionId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Duration { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string PractitionerTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Cost { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CashPercentage { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CashDepositCurrencySwiftCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RegulationsGoverning { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RegulationsGoverningDetail { get; set; }

        public string MainCustomerDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DemandCondition { get; set; }

        public string GrantConditionTitle { get; set; }
        public string MutualPerson { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ContractDetails { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(YYYY/MM/DD)")]
        public string ContractDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ContractNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public StakeholderInfo StakeholderInfo { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string SanctionDuration { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SanctionDescription { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string SanctionApprovalReference { get; set; }

        public List<Assurance> Assurances { get; set;}

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string EconomicalSectionISICCode { get; set; }
        public string Passengers { get; set; }

        public string Requester { get; set; }

        public List<string> SignerCustomerNumber { get; set; }

        public List<string> SignerRelationTypeId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string PersonnelCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CommissionAmount { get; set; }

        public string PreferredRate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string GracePeriod { get; set; }
        public string MainCustomerDepositIban { get; set; }
        public bool MainCustomerDepositIsDigital { get; set; }
        public List<string> WithdrawDepositCustomerNumbers { get; set; }
        public bool UsePreviousData { get; set; }
    }

    public class Guarantor
    {
        public string GuarantorCustomerNumber { get; set; }
        public string GuarantorPercentage { get; set; }
    }
    public class Assurance
    {
        public string AssuranceSerial { get; set; }

        public string AssurancePercent { get; set; }

        public string AssuranceCommissionPercent { get; set; }

        public string AssuranceCommissionPreferredRate { get; set; }
       
        public string AssuranceDescription { get; set; }

        public string NeededAssuranceAmount { get; set; }
    }

    public class StakeholderInfo
    {
        public string StakeholderCustomerNumber { get; set; }
        public bool? StakeholderIsStateOwned { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string StakeholderPractitionerTypeCode { get; set; }

        public bool? StakeholderIsReal { get; set; }
        public string StakeholderName { get; set; }
        public string StakeholderLastName { get; set; }
        public string StakeholderNationalCode { get; set; }
        public string StakeholderPostalCode { get; set; }
        public string StakeholderAddress { get; set; }
        public string StakeholderPhoneNumber { get; set; }
        public string StakeholderCertificationNumber { get; set; }
        public bool? StakeholderIsForeign { get; set; }
    }
}
