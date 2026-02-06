using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models.SubModels
{
    public class TheCCompanyResponse
    {
        [JsonProperty("Name")]
        public string Name { get; set; }

        [JsonProperty("NationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("SignatureAuthorityDesc")]
        public string SignatureAuthorityDesc { get; set; }

        [JsonProperty("TheCCompanyPersonList")]
        public List<TheCompanyPersonResponse> TheCCompanyPersonList { get; set; }
    }

    public class TheCCompanyResult
    {
        public string Name { get; set; }

        public string NationalCode { get; set; }

        public string SignatureAuthorityDesc { get; set; }

        public List<TheCompanyPersonResult> TheCCompanyPersonList { get; set; }

        public static TheCCompanyResult Set(TheCCompanyResponse companyResponse)
        {
            if (companyResponse is null)
                return null;

            return new TheCCompanyResult
            {
                Name = companyResponse?.Name,
                NationalCode = companyResponse?.NationalCode,
                SignatureAuthorityDesc = companyResponse?.SignatureAuthorityDesc,
                TheCCompanyPersonList = companyResponse.TheCCompanyPersonList.AnyNotNull() ? companyResponse.TheCCompanyPersonList.Select(TheCompanyPersonResult.Set).ToList() : null,
            };
        }
    }
}
