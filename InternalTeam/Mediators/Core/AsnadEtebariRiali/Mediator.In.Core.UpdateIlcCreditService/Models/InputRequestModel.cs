using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.UpdateIlcCreditService.Models
{
    public interface IRequestModel { }
    public class InputRequestModel : IRequestModel
    {
        public string DepositNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string StartDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string EndDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string PrePaymentPercent { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string InterPaymentPercent { get; set; }
        public string EconomicalCode { get; set; }
        public string ISICCode { get; set; }
        public string InsuranceNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string InsuranceExpireDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string LcProductWorth { get; set; }
        public string DepositNumberInEmployerBank { get; set; }
        public string PerformaNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string PerformaStartDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string PerformaEndDate { get; set; }
        public string ProductReceivePlace { get; set; }
        public string TotalDestinationPlace { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string StartingCity { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string DestinationCity { get; set; }
        public string OpenerAdvisorCode { get; set; }
        public string AdvisingAdvisorCode { get; set; }
        public string ReceiverBranchCode { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SupplierResourcesId { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ConfirmInstructionsId { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string TraitId { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AvailableWithId { get; set; }
        public string TransportDays { get; set; }
        public string UcVersion { get; set; }
        public string BeneficiaryType { get; set; }
        public string BeneficiaryName { get; set; }
        public string BeneficiaryLastName { get; set; }
        public string IbanNumber { get; set; }
        public string BeneficiaryAddress { get; set; }
        public string ProducerInfo { get; set; }
        public string Comment { get; set; }
        public string DurablePaymentDetails { get; set; }
        public string CostsDetail { get; set; }
        public string ProductDescription { get; set; }
        public string GuaranteePercent { get; set; }
        public string GuarantorCustomerNumber { get; set; }
        public string NationalCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CreditNumber { get; set; }
    }
}
