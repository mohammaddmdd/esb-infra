using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Core.AddChequeAssurance.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CustomerNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int AssuranceTypeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string MortgageDuration { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string MortgageStartDate { get; set; }

        public bool? IsSpecial { get; set; }

        public int? BranchCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ChequeNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string ChequeUsableAmount { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int BankCode { get; set; }
        public string RelatedFileNumber { get; set; }
        public List<string> AttCode { get; set; }
        public List<string> AttValue { get; set; }
        public List<Detail> Owners { get; set; }
        public List<Detail> Signers { get; set; }
        public List<Detail> Endorsers { get; set; }
        public string UniqueTrackingCode { get; set; }
    }
    public class Detail
    {
        public string CustomerNumber { get; set; }
        public string FullName { get; set; }
        public string  FatherName { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string  BirthDate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string  IdentityNumber { get; set; }
        public string  RegistrationPlace { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string  NationalCode { get; set; }
        public string  Job { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string  PostalCode { get; set; }
        public string Address { get; set; }

    }

}

