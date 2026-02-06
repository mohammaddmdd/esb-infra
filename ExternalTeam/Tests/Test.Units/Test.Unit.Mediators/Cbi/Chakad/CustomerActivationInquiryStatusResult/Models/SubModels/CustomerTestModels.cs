
using Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Helpers;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerActivationInquiryStatusResult.Models.SubModels
{
    public class CustomerTest
    {
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public static CustomerTest Create(SearchCustomerByNumberResultTest result)
        {
            if (result?.ResultData == null)
                return null;
            var customerType = CommonHelper.GetCustomerType(result.ResultData.CustomerType);
            return new CustomerTest
            {
                IdCode = result.ResultData.NationalCode,
                IdType = customerType,
                ShahabId = result.ResultData.Shahab
            };
        }
    }
}
