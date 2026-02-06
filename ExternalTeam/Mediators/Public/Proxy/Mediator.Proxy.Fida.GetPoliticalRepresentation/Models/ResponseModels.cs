using Mediator.Proxy.Fida.GetPoliticalRepresentation.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json;

namespace Mediator.Proxy.Fida.GetPoliticalRepresentation.Models
{
    public class NixResponse
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public NixResultData ResultData { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }
}
