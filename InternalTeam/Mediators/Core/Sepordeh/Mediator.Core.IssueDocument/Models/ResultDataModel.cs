using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.Core.IssueDocument.Models
{
    public interface IResponseBody { }
    public class ResultDataModel : IResponseBody
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string Transactiondate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }

        public static string Create(Message message, string transactionId, string transactionDate, string transactionCode = null)
        {
            return new ResultDataModel
            {
                IsSuccess = message.RsCode == 1,
                Transactiondate = transactionDate,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                TransactionId = transactionId,
                TransactionCode = transactionCode
            }.ToJson();
        }
    }

    public class ResultDataModelIncludeDocNum : ResultDataModel
    {
        public string DocumentNumber { get; set; }
        public static string Create(Message message, string transactionId, string transactionDate, string transactionCode = null, string documentNumber = null)
        {
            return new ResultDataModelIncludeDocNum
            {
                IsSuccess = message.RsCode == 1,
                Transactiondate = transactionDate,
                RsCode = message.RsCode,
                Message = message.FaMessage,
                TransactionId = transactionId,
                TransactionCode = transactionCode,
                DocumentNumber = documentNumber
            }.ToJson();
        }
    }
}