using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.ModernBanking.DeleteAgents.Models
{
    public class InputRequestTestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string AgentNationalCode { get; set; }
    }
}