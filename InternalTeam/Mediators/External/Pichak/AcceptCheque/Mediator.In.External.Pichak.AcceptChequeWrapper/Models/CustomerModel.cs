namespace Mediator.In.External.Pichak.AcceptChequeWrapper.Models
{
    class CustomerModel
    {
        public string RsCode { get; set; }
        public string Message { get; set; }
        public bool IsSuccess { get; set; }
        public ResultData ResultData { get; set; }
    }

    class ResultData
    {
        public string CustomerType { get; set; }
        public string NationalCode { get; set; }
        public string Shahab { get; set; }
        public string UniversalId { get; set; }
    }
}
