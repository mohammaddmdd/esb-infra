using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Core.InquiaryFinalTrxStatus.End.Models
{
    public class TransactionResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public TransactionModel ResultData { get; set; }

        public static TransactionResultModel Set(Message message)
        {

            return new TransactionResultModel
            {
                RsCode = message.RsCode,
                IsSuccess = false,
                Message = message.FaMessage
            };
        }
    }
    public class TransactionModel
    {
        public TransactionKind? TransactionKind { get; set; }
        public TransactionState TransactionStatus { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionCode { get; set; }
        public string TransactionDate { get; set; }
    }
    
}
