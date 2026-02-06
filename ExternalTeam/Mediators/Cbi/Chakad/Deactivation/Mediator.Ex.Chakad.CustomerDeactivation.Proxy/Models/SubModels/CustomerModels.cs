using Mediator.Ex.Chakad.CustomerDeactivation.Proxy.Helpers;

namespace Mediator.Ex.Chakad.CustomerDeactivation.Proxy.Models.SubModels
{
    public class CustomerResult
    {
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public static CustomerResult Create(SearchCustomerByNumberResponse response)
        {
            if (response?.ResultData == null)
                return null;

            var customerType = CommonHelper.GetCustomerType(response.ResultData.CustomerType);

            return new CustomerResult
            {
                IdCode = response.ResultData.NationalCode,
                IdType = customerType,
                ShahabId = response.ResultData.Shahab
            };
        }
    }
}
