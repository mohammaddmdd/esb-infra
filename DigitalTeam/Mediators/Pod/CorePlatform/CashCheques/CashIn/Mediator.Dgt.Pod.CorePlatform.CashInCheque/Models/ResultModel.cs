using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Dgt.Pod.CorePlatform.CashInCheque.Models
{
    public class Result
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public string Transactiondate { get; set; }

        public string TransactionId { get; set; }

        public string TransactionCode { get; set; }

        public static Result Create(Message message, IssueDocumentResult issueDocumentResult, bool isSuccess)
        {
            if (message == null)
                return null;

            var result = new Result()
            {
                IsSuccess = isSuccess,
                RsCode = message.RsCode,
                Message = message.FaMessage
            };

            if (issueDocumentResult != null)
            {
                result.Transactiondate = issueDocumentResult.Transactiondate;
                result.TransactionId = issueDocumentResult.TransactionId;
                result.TransactionCode = issueDocumentResult.TransactionCode;
            }

            return result;
        }
    }
}