using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.LoanSettlement
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string FileNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string GlEntity { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;WhiteList(DEPOSIT,ACCOUNT)")]
        public string Type { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string Amount { get; set; }

        public string EffectiveDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        public string Location { get; set; }

        public string InterestGlEntity { get; set; }
    }
}
