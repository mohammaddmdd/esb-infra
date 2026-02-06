namespace Mediator.Ex.In.Ahkam.AccountBlock.Result.Models
{
    public class AccountBlockResponse
    {
        public bool? IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string BlockOrUnBlockLetterId { get; set; }
        public string TransactionDate { get; set; }
    }
}
