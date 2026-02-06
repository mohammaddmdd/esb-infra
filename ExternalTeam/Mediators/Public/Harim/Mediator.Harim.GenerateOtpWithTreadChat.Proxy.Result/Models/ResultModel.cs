using ServiceBus.ApiGateway.Core.Business.Models;
using Mediator.Harim.GenerateOtpWithTreadChat.Proxy.Result.Shares;

namespace Mediator.Harim.GenerateOtpWithTreadChat.Proxy.Result.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public static Result Create(Message message)
        {
            if (message is null) return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }
    }
}
