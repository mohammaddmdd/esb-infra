using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Cms.IssuePin.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public PinTypeEnum PinType { get; set; }
    }

    public enum PinTypeEnum
    {
        pin1 = 1,
        pin2 = 2,
        pin1Andpin2 = 3
    }
}
