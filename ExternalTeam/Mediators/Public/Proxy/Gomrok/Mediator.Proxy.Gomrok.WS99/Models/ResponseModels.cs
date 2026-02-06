using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Proxy.Gomrok.WS99.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Proxy.Gomrok.WS99.Models;

public class NixResponse
{
    public int RsCode { get; set; }

    public bool IsSuccess { get; set; }

    public string Message { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public NixResultData ResultData { get; set; }

    public List<ErrorItem> ErrorList { get; set; }
}
