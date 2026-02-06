
namespace Mediator.Ex.Safteh.DeleteRequest.Calculator.Models
{
    public class OutputRequest
    {
        public string OperationType { get; set; }
        public string RequestId { get; set; }
        public string SignedPdf { get; set; }

        public static object Create(BankSignResultDataInputRequest bankSignResult, InputRequest inputRequest)
        {
            if (inputRequest is null || bankSignResult is null)
                return null;
            return new OutputRequest
            {
                OperationType = inputRequest.OperationType,
                RequestId = inputRequest.RequestId,
                SignedPdf = bankSignResult.SignedData
            };
        }
    }
}
