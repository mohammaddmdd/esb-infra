namespace Mediator.Pichak.AcceptChequeAggregator.Models
{
    class ResultData
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string BankCode { get; set; }
        public string SayadId { get; set; }
        public string RequestTraceId { get; set; }
    }

    class RequestModel
    {
        public string BankCode { get; set; }
        public string SayadId { get; set; }
        public short? Accept { get; set; }
        public string AcceptDescription { get; set; }
        public string Acceptor { get; set; }
        public string AcceptorAgent { get; set; }
    }
}
