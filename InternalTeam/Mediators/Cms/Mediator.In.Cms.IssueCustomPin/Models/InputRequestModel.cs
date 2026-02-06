using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Cms.IssueCustomPin.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CardNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string PinType { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Pin { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

    }
}
