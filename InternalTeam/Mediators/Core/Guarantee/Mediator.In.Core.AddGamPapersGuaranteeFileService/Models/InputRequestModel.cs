using Mediator.In.Core.AddGamPapersGuaranteeFileService.Helpers;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.In.Core.AddGamPapersGuaranteeFileService.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestIdentifier { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MainCustomerNumber { get; set; }

        public List<string> CustomerNumbers { get; set; }

        public string GuarantorCustomerNumber { get; set; }

        public List<string> GuarantorPercentage { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string GuaranteeTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CurrencySwiftCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string EconomicalSectionId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Duration { get; set; }

        public string PractitionerTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CashPercentage { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RegulationsGoverning { get; set; }

        public string RegulationsGoverningDetail { get; set; }

        public string MainCustomerDepositNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Cost { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CashDepositCurrencySwiftCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DemandCondition { get; set; }

        public string CentralBankRequestNumber { get; set; }

        public string MutualPerson { get; set; }

        public string ContractDetails { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ContractDate { get; set; }

        public string ContractNumber { get; set; }

        public string StakeholderName { get; set; }

        public string StakeholderLastName { get; set; }

        public string StakeholderNationalCode { get; set; }

        public string StakeholderCertificationNumber { get; set; }

        public string StakeholderAddress { get; set; }

        public string StakeholderPostalCode { get; set; }

        public string StakeholderPhoneNumber { get; set; }

        public bool? StakeholderIsStateOwned { get; set; }

        public string StakeholderPractitionerTypeCode { get; set; }

        public string StakeholderCustomerNumber { get; set; }

        public bool? StakeholderIsReal { get; set; }

        public bool? StakeholderIsForeign { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string PurchaseInvoiceDate { get; set; }

        public string PurchaseInvoiceNumber { get; set; }

        public string PurchaseInvoiceTopic { get; set; }

        public string PurchaseInvoiceDescription { get; set; }

        public string BankAccountNumber { get; set; }

        public bool? ThirdPartIsReal { get; set; }

        public string ThirdPartName { get; set; }

        public string ThirdPartLastName { get; set; }

        public string ThirdPartNationalCode { get; set; }

        public string GrantConditionTitle { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Requester { get; set; }

        public void ValidateNumericGuarantorPercentage()
        {
            if (GuarantorPercentage.AnyNotNull())
            {
                List<ErrorItem> errors = [];

                for (int i = 0; i < GuarantorPercentage.Count; i++)
                {
                    if (!string.IsNullOrWhiteSpace(GuarantorPercentage[i]) && !StringHelper.IsDigit(GuarantorPercentage[i]))
                    {
                        errors.Add(new ErrorItem { Code = 1038, ParamName = nameof(GuarantorPercentage), ParamPath = $"GuarantorPercentage[{i}]" });
                    }
                }

                if (errors.Count != 0)
                {
                    throw new MediatorException("Invalid input request.", 1038, errors);
                }
            }
        }
    }
}
