namespace Mediator.Pichak.IssueChequeEnd.Models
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

}
