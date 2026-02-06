using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Core.AsnadEtebariRiali.AddSanctionToIlcCreditService.Models
{
    public interface IRequestModel { }
    public class InputRequestModelTest : IRequestModel
    {

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CreditNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string ApprovalReference { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Description { get; set; }
        public string AssuranceTypeDescription { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString")]
        public string PreferedRate { get; set; }
        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string AssuranceTypePercent { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int Duration { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int SanctionDuration { get; set; }
        public long? AssuranceTypeId { get; set; }

    }
}

