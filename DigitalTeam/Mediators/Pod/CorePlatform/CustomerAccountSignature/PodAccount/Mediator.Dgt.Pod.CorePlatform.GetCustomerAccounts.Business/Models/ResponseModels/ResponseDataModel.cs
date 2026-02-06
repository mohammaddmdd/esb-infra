namespace Mediator.Dgt.Pod.CorePlatform.GetCustomerAccounts.Business.Models.ResponseModels
{
    public class ResponseData
    {

        public string ReferenceNumber { get; set; }

        public int? Count { get; set; }

        public string Ott { get; set; }

        public List<ResponseCustomerAccounts> CustomerAccounts { get; set; }
    }
}
