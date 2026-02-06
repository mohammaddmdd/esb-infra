using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.ModernBanking.Transit.Models
{
    public interface IRequestBody { }

    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        public int InstanceId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransitionName { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Data Data { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string RowVersion { get; set; }
        public int? OTP { get; set; }
    }
    public class Data
    {
        [JsonProperty(Required = Required.Always)]
        public bool IsSigned { get; set; }

    }
}
