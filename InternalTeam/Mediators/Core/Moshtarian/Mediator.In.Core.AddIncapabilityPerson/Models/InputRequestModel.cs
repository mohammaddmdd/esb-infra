using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Core.AddIncapabilityPerson.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string CustomerNumber { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string BirthDate { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FatherName { get; set; }
        public string BirthCertificateNumber { get; set; }
        public string NationalCode { get; set; }
        public bool? IsForeign { get; set; }

        public string Description { get; set; }
        
        public string CourtExporter { get; set; }
        
        public string CourtLetterMailNumber { get; set; }
        
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")] 
        public string CourtLetterMailDate { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string ReferenceReporterType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")] 
        public string IncapableType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(YYYY/MM/DD)")]
        public string IssuanceIncapableDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<EntryMails> EntryMails { get; set; }
    }
    
    public class EntryMails
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")] 
        public string Number { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)")]
        public string MailDate { get; set; }

        public string BlackListEntryMailDescription { get; set; }
    }
}

