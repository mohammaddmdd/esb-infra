using Newtonsoft.Json;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry.Shared;
using ResultData = Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry.Models.SubModels.ResultData;

namespace Mediator.Ex.Sitaad.SabteAhval.MarriageInquiry.Models;

public class Result
{
    public bool IsSuccess { get; set; }

    public int RsCode { get; set; }

    public string Message { get; set; }

    public List<ErrorItem> ErrorList { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public ResultData ResultData { get; set; }

    public static Result Create(Message message, Response response = null)
    {
        if (message is null)
            return null;

        return new Result
        {
            RsCode = message.RsCode,
            Message = message.FaMessage,
            IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
            ResultData = ResultData.Create(response)
        };
    }
}
