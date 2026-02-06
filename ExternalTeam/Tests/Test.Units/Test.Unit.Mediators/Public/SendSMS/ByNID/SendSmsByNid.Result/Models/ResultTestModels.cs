namespace Test.Unit.Mediators.Public.SendSMS.ByNID.SendSmsByNid.Result.Models
{
    public class BaseResultTest
    {
        public int RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
    }

    public class SearchCustomerFailedResultTest : BaseResultTest { }
    public class SearchCustomerSuccessResultTest : BaseResultTest
    {
        public CustomerTest ResultData { get; set; }
    }
}
