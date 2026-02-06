namespace Mediator.Proxy.TaxPayer.BankTransactionsRequest.Models.SubModels
{
    public class ResponseDetail
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public object ResultData { get; set; }
    }
}