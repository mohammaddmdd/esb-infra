using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.In.SSO.ChakadApp.DigitalSignatureReq.Models;

public class Result
{
    public int RsCode { get; set; }

    public string Message { get; set; }

    public bool IsSuccess { get; set; }

    public List<ErrorItem> ErrorList { get; set; }

    public static Result Create(Message message, Response response)
    {
        if (message is null || response is null) 
            return null;

        return new Result
        {
            IsSuccess = response.IsSuccess,
            RsCode = message.RsCode,
            Message = message.FaMessage
        };
    }

    public static Result Create(Message message)
    {
        if (message is null) 
            return null;

        return new Result
        {
            IsSuccess = false,
            RsCode = message.RsCode,
            Message = message.FaMessage
        };
    }
}
