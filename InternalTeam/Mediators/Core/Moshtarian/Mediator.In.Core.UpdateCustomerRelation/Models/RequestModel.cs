using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.UpdateCustomerRelation.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string RelatedCustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string RelationType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string SharePercent { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string StartDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string EndDate { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string VotingRights { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ManualId { get; set; }

        public string Signature { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string ProxyNumber { get; set; }

        public string UnLimitedDate { get; set; }
    }
}
