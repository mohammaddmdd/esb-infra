using Mediator.Ex.Chakad.CustomerDeactivation.Result.Helpers;

namespace Mediator.Ex.Chakad.CustomerDeactivation.Result.Models.SubModels
{
    public class OrganizationResult
    {
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public static OrganizationResult Create(SearchCustomerByNumberResponse response)
        {
            if (response?.ResultData == null)
                return null;

            var customerType = CommonHelper.GetCustomerType(response.ResultData.CustomerType);

            return new OrganizationResult
            {
                IdCode = response.ResultData.NationalCode,
                IdType = customerType,
                ShahabId = response.ResultData.Shahab
            };
        }
    }
}
