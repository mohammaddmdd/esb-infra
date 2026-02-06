namespace Mediator.In.Core.UnblockAmountForBourse.Result.Models
{
    public class ResponseModel
    {
        public bool IsSuccess { get; set; }

        public string Message { get; set; }

        public int RsCode { get; set; }

        public string TransactionDate { get; set; }
    }
}
