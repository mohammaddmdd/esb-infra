using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Barat.GetBaratCode.Models.SubModels
{
    public class IssuerInput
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
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomerGenderType { get; set; }
        
        public string PostalCode { get; set; }
    }

    public class IssuerOutput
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

        [JsonProperty("customerGenderType")]
        public string CustomerGenderType { get; set; }

        [JsonProperty("postalCode")]
        public string PostalCode { get; set; }

        public static IssuerOutput Create(IssuerInput issuer)
        {
            if (issuer is null)
                return null;

            return new IssuerOutput
            {
                ShahabId = issuer.ShahabId,
                IdNumber = issuer.IdNumber,
                BirthDate = issuer.BirthDate,
                PostalCode = issuer.PostalCode,
                PhoneNumber = issuer.PhoneNumber,
                CustomerType = issuer.CustomerType,
                BirthCityCode = issuer.BirthCityCode,
                NameAndFamily = issuer.NameAndFamily,
                NationalIdNumber = issuer.NationalIdNumber,
                RegistrationDate = issuer.RegistrationDate,
                CustomerGenderType = issuer.CustomerGenderType,
                RegistrationCityCode = issuer.RegistrationCityCode,                
            };
        }
    }
}
