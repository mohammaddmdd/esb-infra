using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.UpdateLegalCustomer.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CustomerNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string AdvertisementDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string OfficialPaperDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AdvertisingNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string OfficialPaperNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string ExpirationDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerGroup { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RegistrationLocation { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string EconomicalSection { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string EconomicalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ResidentialStatus { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Regex(^(0));Length(11:11)")]
        public string ContactNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Regex(^(09));Length(11:11)")]
        public string MobileNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RegisteredCapital { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Assets { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string EmployedCount { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SalesAmount { get; set; }

        public bool? IsPolitical { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string LegalPresenceFromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string LegalPresenceToDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NewCustomerLevel { get; set; }

        public string Membership { get; set; }

        public bool? IsIntroductionLetter { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string EstablishmentType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FinancialEstablishmentType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string StockStatus { get; set; }

        public string Address { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string YearlySalary { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ActivityLevelValue { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ActivityLevelSelect { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CardNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string EndDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CardRegisterLocation { get; set; }

        public string Picture { get; set; }

        public string Description { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RelatedCustomerNumber { get; set; }
        public string LatinAddress { get; set; }
        public string LatinName { get; set; }

    }
}
