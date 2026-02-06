using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.ModernBanking.UserAccessInfo
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>2941")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int AuthenticationMethod { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Subsystem { get; set; }

    }

} 