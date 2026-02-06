using ResultData = Mediator.Ex.Sitaad.Tax.BankInheritance.Models.SubModels.ResultData;
using Mediator.Ex.Sitaad.Tax.BankInheritance.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.Sitaad.Tax.BankInheritance.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.BankInheritance.Models;

public class Result
{
    public bool IsSuccess { get; set; }

    public int RsCode { get; set; }

    public string Message { get; set; }

    public List<ErrorItem> ErrorList { get; set; }

    [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
    public ResultData ResultData { get; set; }

    internal static Result Create(Message message, Data data = null)
    {
        if (message is null)
            return null;

        return new Result
        {
            IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
            Message = message.FaMessage,
            RsCode = message.RsCode,
            ResultData = ResultData.Set(data)
        };
    }
}
