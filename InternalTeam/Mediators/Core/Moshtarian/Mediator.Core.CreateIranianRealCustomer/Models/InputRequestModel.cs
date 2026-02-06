using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.CreateIranianRealCustomer.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString;PDateTime(yyyy/MM/dd)")]
        public string Birthdate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString;Regex(^(09))")]
        public string CellPhoneNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString")]
        public string PostalCode { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SsoId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string State { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string City { get; set; }

        public string MainStreet { get; set; }

        public string Plaque { get; set; }

        public string IdentificationDocType { get; set; }

        public string IdentificationDoc { get; set; }

        public string BirthLocation { get; set; }

        public string RegisterLocation { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string Education { get; set; }

        public string NationalCodeSerialNumber { get; set; }

        public List<JobTypeCodeAndDescription> JobTypeCodeAndDescription { get; set; }
    }

    public class JobTypeCodeAndDescription
    {
        public string Code { get; set; }
        public string Description { get; set; }
    }

}