namespace Mediator.Ex.SendSms.SendSmsByNid.Result.Models
{
    public class BaseResult
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }

    public class SearchCustomerFailedResult : BaseResult { }
    public class SearchCustomerSuccessResult : BaseResult
    {
        public Customer ResultData { get; set; }
    }
}
