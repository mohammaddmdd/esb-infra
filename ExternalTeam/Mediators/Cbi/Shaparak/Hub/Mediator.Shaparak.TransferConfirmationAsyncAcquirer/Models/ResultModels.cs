using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Shaparak.TransferConfirmationAsyncAcquirer.Models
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
                RsCode = message.RsCode,
                IsSuccess = message.RsCode == 1,
                Message = message.FaMessage
            };
        }
    }
}
