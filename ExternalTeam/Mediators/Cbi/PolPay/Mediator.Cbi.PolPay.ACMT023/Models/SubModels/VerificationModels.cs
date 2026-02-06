using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Cbi.PolPay.ACMT023.Models.SubModels
{
    public class Verification
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string IdentificationCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PartyName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string PartyPostalCode { get; set; }

        public string PartyAddressLine { get; set; }
               
        public string PartyBirthDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PartyCityOfBirth { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PartyCountryOfBirth { get; set; }

        [Description("کد شهاب")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PartyId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PartyNamePrefix { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PartyFamilyName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PartyMobileNumber { get; set; }

        public string PartyEmailAddress { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PartyIBAN { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string PartyIBANStatus { get; set; }        
    }
}
