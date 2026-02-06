using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Core.GeneralAddAssurance.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CustomerNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string AssuranceTypeCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public decimal Price { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int MortgageDuration { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string MortgageStartDate { get; set; }
        public List<string> AttCode { get; set; }
        public List<string> AttValue { get; set; }
        public string Location { get; set; }
    }
}
