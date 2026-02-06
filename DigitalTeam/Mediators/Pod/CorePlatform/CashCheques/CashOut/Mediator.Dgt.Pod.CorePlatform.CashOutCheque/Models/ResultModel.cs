using Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Shared;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.Pod.CorePlatform.CashOutCheque.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public string Transactiondate { get; set; }

        public string TransactionId { get; set; }

        public string TransactionCode { get; set; }

        public static Result Create(Message message)
        {
            if (message == null)
                return null;

            var result = new Result()
            {
                IsSuccess = message.RsCode == (int)RsCodeTypes.SuccessResult,
                RsCode = message.RsCode,
                Message = message.FaMessage
            };

            return result;
        }
    }
}