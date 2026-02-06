using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.InquiryClientInfoDbRequest.Models
{
    public interface IRequestBody { }
    public class InputRequestModel : IRequestBody
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ApiKey { get; set; }
        [JsonProperty(Required = Required.Always)]
        public Zone Zone { get; set; }

    }

    public enum Zone
    {
        Trust,
        Untrust
    }
}