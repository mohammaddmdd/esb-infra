using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.UnblockDepositAmount
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public string TransactionDate { get; set; }

        public static string Set(Message message, string transactionDate)
        {
            return new Result
            {
                IsSuccess = message.RsCode == 1,
                TransactionDate = transactionDate,
                RsCode = message.RsCode,
                Message = message.FaMessage
            }.ToJson();
        }
    }
}
