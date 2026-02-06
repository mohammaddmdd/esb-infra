using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.PayaSatna.DirectDebits.CancelDDCO.Models
{
    public interface IRequestBody { }

    public class InputRequestModelTest : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string EndToEndId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CancelReason { get; set; }

        public string CancelReasonDescription { get; set; }
    }
}
