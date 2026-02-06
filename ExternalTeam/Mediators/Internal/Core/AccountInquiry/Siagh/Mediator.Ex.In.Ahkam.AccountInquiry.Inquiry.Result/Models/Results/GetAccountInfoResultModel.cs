namespace Mediator.Ex.In.Ahkam.AccountInquiry.Inquiry.Result.Models.Results
{
    public class GetAccountInfoResult
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public ResultData ResultData { get; set; }
    }
}
