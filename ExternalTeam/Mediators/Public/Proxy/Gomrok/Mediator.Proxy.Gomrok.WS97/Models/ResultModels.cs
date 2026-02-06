using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ResultData = Mediator.Proxy.Gomrok.WS97.Models.SubModels.ResultData;

namespace Mediator.Proxy.Gomrok.WS97.Models;

public class Result
{
    public int RsCode { get; set; }

    public bool IsSuccess { get; set; }

    public string Message { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public ResultData ResultData { get; set; }

    public List<ErrorItem> ErrorList { get; set; }

    public static Result Create(Response response)
    {
        if (response is null)
            return null;

        return new Result
        {
            ResultData = ResultData.Create(response.ResultData),
            Message = response.Message,
            IsSuccess = response.IsSuccess,
            RsCode = response.RsCode
        };
    }
}
