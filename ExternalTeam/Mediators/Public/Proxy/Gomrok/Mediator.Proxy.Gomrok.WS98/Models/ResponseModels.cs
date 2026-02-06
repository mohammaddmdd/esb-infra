using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Proxy.Gomrok.WS98.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Proxy.Gomrok.WS98.Models
{
    public class Response
    {
        public bool IsSuccess { get; set; }

        public int RsCode { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }
    }
    public class NixResponse: Response
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public NixResultData ResultData { get; set; }
    }
    public class SitadResponse: Response
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public NixResultData ResultData { get; set; }
    }
}
