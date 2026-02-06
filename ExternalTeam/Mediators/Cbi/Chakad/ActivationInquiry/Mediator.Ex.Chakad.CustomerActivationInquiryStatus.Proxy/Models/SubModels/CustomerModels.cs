using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.Helpers;
using Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.Models;

namespace Mediator.Ex.Chakad.CustomerActivationInquiryStatus.Proxy.SubModels
{
    public class Customer
    {
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public static Customer Create(SearchCustomerByNumberResponse result)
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
