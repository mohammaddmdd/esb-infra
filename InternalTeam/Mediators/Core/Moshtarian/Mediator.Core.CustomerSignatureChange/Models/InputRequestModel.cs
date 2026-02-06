using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.CustomerSignatureChange.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string Signature { get; set; }
    }
}