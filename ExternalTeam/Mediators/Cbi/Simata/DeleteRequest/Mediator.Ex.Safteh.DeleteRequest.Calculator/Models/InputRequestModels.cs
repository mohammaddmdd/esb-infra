
namespace Mediator.Ex.Safteh.DeleteRequest.Calculator.Models
{
    public class InputRequest
    {
        public string OperationType { get; set; }
        public string RequestId { get; set; }
    }
    public class BankSignInputRequest
    {
        public int RsCode { get; set; }

        public string Message { get; set; }

        public bool IsSuccess { get; set; }

        public BankSignResultDataInputRequest ResultData { get; set; }
    }
    public class BankSignResultDataInputRequest
    {
        public string SignedData { get; set; }
    }
}
