using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Cms.DeleteCardServiceItem.Models
{
    public interface IRequestBody { }

    public class RequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long CardServiceId { get; set; }

        public string DeviceIP { get; set; }

        public string TerminalId { get; set; }

        public string TerminalTypeCode { get; set; }
    }
}
