using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.UpdateRealCustomer.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string CustomerNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RegisterZoneNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Title { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Marriage { get; set; }

        public bool? GrowthOrder { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RegisterLocation { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerGroup { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ResidentialStatus { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Religion { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Education { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Surname { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Regex(^(0));Length(11:11)")]
        public string ContactNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "Regex(^(09));Length(11:11)")]
        public string MobileNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string EconomicalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string MarriageDate { get; set; }

        public bool? IsPolitical { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string LegalPresenceFromDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string LegalPresenceToDate { get; set; }

        public bool? IsIntroductionLetter { get; set; }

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
        public string IdentificationInfoNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string IssueDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string ToDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NewCustomerLevel { get; set; }

        public string MemberShip { get; set; }

        public string FirstNameLatin { get; set; }

        public string LastNameLatin { get; set; }

        public string GrandFatherNameLatin { get; set; }

        public string FatherNameLatin { get; set; }

        public string MotherNameLatin { get; set; }

    }
}
