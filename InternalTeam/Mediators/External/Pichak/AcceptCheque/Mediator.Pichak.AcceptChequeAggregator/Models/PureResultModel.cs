namespace Mediator.Pichak.AcceptChequeAggregator.Models
{
    class PureResultModel
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public PureResultData ResultData { get; set; }
    }

    class PureResultData
    {
        public string RequestTraceId { get; set; }
    }
}
