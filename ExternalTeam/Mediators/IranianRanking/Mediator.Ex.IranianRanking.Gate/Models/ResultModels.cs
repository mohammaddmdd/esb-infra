using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Ex.IranianRanking.Gate.Models
{
    public class Result
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public List<ErrorItem> ErrorList { get; set; }

        public static Result? Create(Message message)
            => message is null
                ? null
                : new Result
                {
                    IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult,
                    Message = message.FaMessage,
                    RsCode = message.RsCode
                };
    }
}