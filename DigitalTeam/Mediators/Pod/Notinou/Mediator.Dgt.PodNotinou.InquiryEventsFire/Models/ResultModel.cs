using Mediator.Dgt.PodNotinou.InquiryEventsFire.Shared;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.PodNotinou.InquiryEventsFire.Models;

public class Result
{
    public int RsCode { get; set; }

    public bool IsSuccess { get; set; }

    public string Message { get; set; }

    public List<ErrorItem> ErrorList { get; set; }

    public ResultData ResultData { get; set; }

    public static Result Create(Message message, Response data, ILogger logger)
    {
        if (message == null)
            return null;

        return new Result
        {
            IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
            RsCode = message.RsCode,
            Message = message.FaMessage,
            ResultData = ResultData.Create(data, logger)
        };
    }


}


