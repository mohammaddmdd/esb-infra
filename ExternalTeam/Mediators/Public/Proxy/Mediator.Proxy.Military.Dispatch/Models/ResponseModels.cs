using Mediator.Proxy.Military.Dispatch.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Newtonsoft.Json;

namespace Mediator.Proxy.Military.Dispatch.Models
{
    public class ResponseBase 
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public List<ErrorItem> ErrorList { get; set; }

    }
    public class Response :ResponseBase
    {
        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResponseResultData ResultData { get; set; }
        
    }

    public class DgtResponse : ResponseBase
    {

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public DgtResponseResultData ResultData { get; set; }

    }
}
