using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Cms.GetCardAccountDetailInfoV2.Models
{
    public class RequestModel
    {
        public string CardNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ViewDetailType { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string FileNumber { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string NationalId { get; set; }

        public string ClientType { get; set; }
    }
}
