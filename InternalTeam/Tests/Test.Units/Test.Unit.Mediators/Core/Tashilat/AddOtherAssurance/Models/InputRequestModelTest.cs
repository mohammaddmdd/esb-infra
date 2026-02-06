using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.Tashilat.AddOtherAssurance.Models
{
    public class InputRequestModelTest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;")]
        public string AssuranceTypeCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Price { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string MortgageDuration { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;PDateTime(yyyy/MM/dd)")]
        public string MortgageStartDate { get; set; }

        public List<string> AttCode { get; set; }

        public List<string> AttValue { get; set; }
    }
}
