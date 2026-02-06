using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ESBResultData = Mediator.Proxy.Gomrok.WS94.Models.SubModels.ResultData;

namespace Mediator.Proxy.Gomrok.WS94.Models;

public class Result
{
    public int RsCode { get; set; }

    public bool IsSuccess { get; set; }

    public string Message { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public ESBResultData ResultData { get; set; }

    public List<ErrorItem> ErrorList { get; set; }

    public static Result Create(NixResponse response)
    {
        if (response is null)
            return null;

        return new Result
        {
            ResultData = ESBResultData.Create(response.ResultData),
            Message = response.Message,
            IsSuccess = response.IsSuccess,
            RsCode = response.RsCode
        };
    }
    public static Result Create(SitadResponse response)
    {
        if (response is null)
            return null;

        return new Result
        {
            ResultData = ESBResultData.Create(response.ResultData),
            Message = response.Message,
            IsSuccess = response.IsSuccess,
            RsCode = response.RsCode
        };
    }
}
