using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result.Helpers;
namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Result.Models.SubModels
{
    public class Customer
    {
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public static Customer Create(SearchCustomerByNumberResult result)
        {
            if (result?.ResultData == null)
                return null;
            var customerType = CommonHelper.GetCustomerType(result.ResultData.CustomerType);
            return new Customer
            {
                IdCode = result.ResultData.NationalCode,
                IdType = customerType,
                ShahabId = result.ResultData.Shahab
            };
        }
    }
}
