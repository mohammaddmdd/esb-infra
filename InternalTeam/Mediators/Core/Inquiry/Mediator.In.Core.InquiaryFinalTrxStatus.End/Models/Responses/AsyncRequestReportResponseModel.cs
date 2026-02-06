namespace Mediator.In.Core.InquiaryFinalTrxStatus.End.Models.Responses
{
    public class AsyncRequestReportResponseModel
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public AsyncResponseModel ResultData { get; set; }
    }

    public class AsyncResponseModel {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public List<AsyncResponseResult> ResultData { get; set; }
    }

    public class AsyncResponseResult
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string TransactionId { get; set; }
    }
}
