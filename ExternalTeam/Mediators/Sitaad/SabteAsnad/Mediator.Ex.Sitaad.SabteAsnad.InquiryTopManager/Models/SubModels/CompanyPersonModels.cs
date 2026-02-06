using ServiceBus.ApiGateway.Core.Business.Mediator;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models.SubModels
{
    public class TheCompanyPersonResponse
    {
        [JsonProperty("BirthDateSH")]
        public string BirthDateSH { get; set; }

        [JsonProperty("FatherNameFA")]
        public string FatherNameFA { get; set; }
        
        [JsonProperty("FirstNameFA")]
        public string FirstNameFA { get; set; }
        
        [JsonProperty("LastNameFA")]
        public string LastNameFA { get; set; }
        
        [JsonProperty("NationalityCode")]
        public string NationalityCode { get; set; }

        [JsonProperty("TheCCompanyPersonPostList")]
        public List<CompanyPersonPostResponse> TheCCompanyPersonPostList { get; set; }
    }

    public class TheCompanyPersonResult
    {        
        public string BirthDateSH { get; set; }

        public string FatherNameFA { get; set; }

        public string FirstNameFA { get; set; }

        public string LastNameFA { get; set; }

        public string NationalityCode { get; set; }

        public List<CompanyPersonPostResult> TheCCompanyPersonPostList { get; set; }

        public static TheCompanyPersonResult Set(TheCompanyPersonResponse companyPersonResponse)
        {
            if (companyPersonResponse is null)
                return null;

            return new TheCompanyPersonResult
            {
                BirthDateSH = companyPersonResponse.BirthDateSH,
                FatherNameFA = companyPersonResponse.FatherNameFA,
                FirstNameFA = companyPersonResponse.FirstNameFA,
                LastNameFA = companyPersonResponse.LastNameFA,
                NationalityCode = companyPersonResponse.NationalityCode,
                TheCCompanyPersonPostList = companyPersonResponse.TheCCompanyPersonPostList.AnyNotNull() ? companyPersonResponse.TheCCompanyPersonPostList.Select(CompanyPersonPostResult.Set).ToList() : null
            };
        }
    }
}
