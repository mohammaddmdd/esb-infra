using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.AddRealCustomerToBlackList.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsForeign { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]

        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FirstName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LastName { get; set; }

        public string FatherName { get; set; }

        public string BirthCertificateNumber { get; set; }


        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string BirthDate { get; set; }


        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ExpireDate { get; set; }


        public List<string> Reason { get; set; }


        [JsonProperty(Required = Required.Always)]
        public List<Restriction> Restriction { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ReferenceReporterTypeId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string BirthLocation { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string IdentificationInfoId { get; set; }

        public string IdentificationNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<EntryMails> EntryMails { get; set; }
    }

    public class Restriction
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Id { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ExpiredDate { get; set; }
    }

    public class EntryMails
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string Number { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)")]
        public string MailDate { get; set; }

        public string BlackListEntryMailDescription { get; set; }
    }
}
