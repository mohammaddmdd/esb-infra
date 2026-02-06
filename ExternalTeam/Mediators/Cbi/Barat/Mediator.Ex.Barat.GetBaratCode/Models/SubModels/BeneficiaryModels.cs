using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Barat.GetBaratCode.Models.SubModels
{
    public class BeneficiaryInput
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

    public class BeneficiaryOutput
    {
        [JsonProperty("shahabId")]
        public string ShahabId { get; set; }

        [JsonProperty("nationalIdNumber")]
        public string NationalIdNumber { get; set; }

        [JsonProperty("customerType")]
        public string CustomerType { get; set; }

        [JsonProperty("nameAndFamily")]
        public string NameAndFamily { get; set; }

        [JsonProperty("idNumber")]
        public string IdNumber { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("registrationDate")]
        public string RegistrationDate { get; set; }

        [JsonProperty("birthCityCode")]
        public int BirthCityCode { get; set; }

        [JsonProperty("registrationCityCode")]
        public int RegistrationCityCode { get; set; }

        [JsonProperty("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCode { get; set; }

        [JsonProperty("customerGenderType")]
        public string CustomerGenderType { get; set; }

        [JsonProperty("shebaNumber")]
        public string ShebaNumber { get; set; }

        public static BeneficiaryOutput Create(BeneficiaryInput beneficiary)
        {
            if(beneficiary is null)
                return null;
            return new BeneficiaryOutput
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
