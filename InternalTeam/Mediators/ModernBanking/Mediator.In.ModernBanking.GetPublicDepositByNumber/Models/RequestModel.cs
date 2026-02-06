using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.GetPublicDepositByNumber.Models
{
   public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumber { get; set; }
    }
}
