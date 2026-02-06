using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.CheckNationalCodeByService.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string NationalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsReal { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsForeign { get; set; }
    }
}
