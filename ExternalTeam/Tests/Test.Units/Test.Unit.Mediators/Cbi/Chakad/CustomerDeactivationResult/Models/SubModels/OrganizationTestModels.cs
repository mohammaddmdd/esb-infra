using Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Helpers;

namespace Test.Unit.Mediators.Cbi.Chakad.CustomerDeactivationResult.Models.SubModels
{
    public class OrganizationResultTest
    {
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        public static OrganizationResultTest Create(SearchCustomerByNumberResponseTest response)
        {
            if (response?.ResultData == null)
                return null;
            var customerType = CommonHelper.GetCustomerType(response.ResultData.CustomerType);
            return new OrganizationResultTest
            {
                IdCode = response.ResultData.NationalCode,
                IdType = customerType,
                ShahabId = response.ResultData.Shahab
            };
        }
    }
}
