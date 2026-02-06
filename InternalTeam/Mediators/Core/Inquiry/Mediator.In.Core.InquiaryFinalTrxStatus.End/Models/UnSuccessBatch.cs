namespace Mediator.In.Core.InquiaryFinalTrxStatus.End.Models
{
    public class UnSuccessBatch
    {
        public string TransactionId { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
    }
}
