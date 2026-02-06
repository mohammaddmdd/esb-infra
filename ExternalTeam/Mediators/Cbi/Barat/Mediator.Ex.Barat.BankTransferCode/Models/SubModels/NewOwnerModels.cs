using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Barat.BankTransferCode.Models.SubModels
{
    public class NewOwnerInput
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ShahabId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalIdNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomerType { get; set; }

        public string NameAndFamily { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string IdNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BirthDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RegistrationDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int BirthCityCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int RegistrationCityCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PhoneNumber { get; set; }

        public string PostalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomerGenderType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ShebaNumber { get; set; }
    }

    public class NewOwnerOutput
    {
        [JsonProperty("shahabId", Order = 1, NullValueHandling = NullValueHandling.Ignore)]
        public string ShahabId { get; set; }

        [JsonProperty("nationalIdNumber", Order = 2, NullValueHandling = NullValueHandling.Ignore)]
        public string NationalIdNumber { get; set; }

        [JsonProperty("customerType", Order = 3, NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerType { get; set; }

        [JsonProperty("nameAndFamily", Order = 4, NullValueHandling = NullValueHandling.Ignore)]
        public string NameAndFamily { get; set; }

        [JsonProperty("idNumber", Order = 5, NullValueHandling = NullValueHandling.Ignore)]
        public string IdNumber { get; set; }

        [JsonProperty("birthDate", Order = 6, NullValueHandling = NullValueHandling.Ignore)]
        public string BirthDate { get; set; }

        [JsonProperty("registrationDate", Order = 7, NullValueHandling = NullValueHandling.Ignore)]
        public string RegistrationDate { get; set; }

        [JsonProperty("birthCityCode", Order = 8, NullValueHandling = NullValueHandling.Ignore)]
        public int BirthCityCode { get; set; }

        [JsonProperty("registrationCityCode", Order = 9, NullValueHandling = NullValueHandling.Ignore)]
        public int RegistrationCityCode { get; set; }

        [JsonProperty("phoneNumber", Order = 10, NullValueHandling = NullValueHandling.Ignore)]
        public string PhoneNumber { get; set; }

        [JsonProperty("postalCode", Order = 11, NullValueHandling = NullValueHandling.Ignore)]
        public string PostalCode { get; set; }

        [JsonProperty("customerGenderType", Order = 12, NullValueHandling = NullValueHandling.Ignore)]
        public string CustomerGenderType { get; set; }

        [JsonProperty("shebaNumber", Order = 13, NullValueHandling = NullValueHandling.Ignore)]
        public string ShebaNumber { get; set; }

        public static NewOwnerOutput Create(NewOwnerInput beneficiary)
        {
            if (beneficiary is null)
                return null;
            return new NewOwnerOutput
            {
                ShahabId = beneficiary.ShahabId,
                IdNumber = beneficiary.IdNumber,
                BirthDate = beneficiary.BirthDate,
                PostalCode = beneficiary.PostalCode,
                PhoneNumber = beneficiary.PhoneNumber,
                ShebaNumber = beneficiary.ShebaNumber,
                CustomerType = beneficiary.CustomerType,
                BirthCityCode = beneficiary.BirthCityCode,
                NameAndFamily = beneficiary.NameAndFamily,
                NationalIdNumber = beneficiary.NationalIdNumber,
                RegistrationDate = beneficiary.RegistrationDate,
                CustomerGenderType = beneficiary.CustomerGenderType,
                RegistrationCityCode = beneficiary.RegistrationCityCode,
            };
        }
    }
}
