using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Dgt.Pod.SSO.VerifyEditedUser.Shared;


namespace Mediator.Dgt.Pod.SSO.VerifyEditedUser.Models;

public class Result
{
    public bool IsSuccess { get; set; }

    public int RsCode { get; set; }

    public string Message { get; set; }

    public List<ErrorItem> ErrorList { get; set; }

    public ResultData ResultData { get; set; }

    public static Result Create(Message message, string referenceNumber)
    {
        if (message == null)
            return null;

        return new Result
        {
            IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
            RsCode = message.RsCode,
            Message = message.FaMessage,
            ResultData = ResultData.Create(referenceNumber)
        };
    }
}
