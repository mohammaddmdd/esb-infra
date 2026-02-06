using Mediator.SendSmsByDbRequest.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.SendSmsByDbRequest.Models
{
    public class Result
    {
        public int RsCode { get; set; }

        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public static Result Set(Message message)
        {
            if (message == null)
                return null;
            return new Result
            {
                IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
                Message = message.FaMessage,
                RsCode = message.RsCode
            };
        }
    }
}
