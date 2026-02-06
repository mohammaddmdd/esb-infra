using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Proxy.Gomrok.WS97.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Proxy.Gomrok.WS97.Models;

public class Response
{
    public int RsCode { get; set; }

    public bool IsSuccess { get; set; }

    public string Message { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public ResponseResultData ResultData { get; set; }

    public List<ErrorItem> ErrorList { get; set; }
}
