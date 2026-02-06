using Mediator.OAuth.GetToken.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;

namespace Mediator.OAuth.GetToken.Models;

public class Result
{
    public bool IsSuccess { get; set; }

    public int RsCode { get; set; }

    public string Message { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public SubModels.ResultData ResultData { get; set; }

    public static Result Create(Message message, Response response = null)
    {
        if (message.RsCode != 1)
            response = null;

        return new Result()
        {
            IsSuccess = message.RsCode == 1,
            RsCode = message.RsCode,
            Message = message.FaMessage,
            ResultData = response != null ? SubModels.ResultData.Create(response) : null
        }; 
    }
}
