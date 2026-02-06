using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.AddLegalCustomerToBlackList.Models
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
        public string Name { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RegisterationNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string RegisterationDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string ExpireDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<Restriction> Restriction { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ReferenceReporterTypeId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string RegisterationLocationId { get; set; }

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

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)")]
        public string MailDate { get; set; }

        public string BlackListEntryMailDescription { get; set; }
    }
}

