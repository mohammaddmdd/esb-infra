using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Cms.ChangeCardMainAccountNumber
{
    public interface IRequestBody { }

    public class RequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CardNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MainAccountNumber { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CustomerNo { get; set; }
        public string DeviceIP { get; set; }

        public string TerminalId { get; set; }

        public string TerminalTypeCode { get; set; }
    }
}
