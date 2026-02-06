namespace Mediator.In.Core.UnBlockDepositAmount.Start.Models
{
    public class ResponseModel 
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string Iban { get; set; }
    }
}