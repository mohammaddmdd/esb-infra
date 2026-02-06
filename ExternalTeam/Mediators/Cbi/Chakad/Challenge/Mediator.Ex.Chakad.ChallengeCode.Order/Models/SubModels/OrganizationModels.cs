using Mediator.Ex.Chakad.ChallengeCode.Order.Helpers;

namespace Mediator.Ex.Chakad.ChallengeCode.Order.Models.SubModels
{
    public class OrganizationChallengeCode
    {
        public string ShahabId { get; set; }
        public string IdCode { get; set; }
        public int IdType { get; set; }
        internal static OrganizationChallengeCode Create(SearchCustomerByNumberBodyResultData result)
        {
            if (result?.ResultData == null) return null;
            var customerType = CommonHelper.GetCustomerType(result.ResultData.CustomerType);
            return new OrganizationChallengeCode
            {
                IdCode = result.ResultData.NationalCode,
                IdType = customerType,
                ShahabId = result.ResultData.Shahab
            };
        }
    }
}
