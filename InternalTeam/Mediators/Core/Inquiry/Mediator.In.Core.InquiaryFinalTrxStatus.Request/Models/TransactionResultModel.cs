using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.In.Core.InquiaryFinalTrxStatus.Request.Models
{
    public class TransactionResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public TransactionModel ResultData { get; set; }
    }
    public class TransactionModel
    {
        public TransactionKind? TransactionKind { get; set; }
        public TransactionState TransactionStatus { get; set; }
        public string DocumentNumber { get; set; }
        public string TransactionCode { get; set; }
        public string TransactionDate { get; set; }
        public long? ModuleApiId { get; set; }
    }
}
