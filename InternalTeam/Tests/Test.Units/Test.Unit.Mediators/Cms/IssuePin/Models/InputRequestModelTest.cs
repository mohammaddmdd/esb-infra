using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Cms.IssuePin.Models
{
    internal class InputRequestModelTest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public PinTypeEnum PinType { get; set; }
    }

    internal enum PinTypeEnum
    {
        pin1 = 1,
        pin2 = 2,
        pin1Andpin2 = 3
    }
}
