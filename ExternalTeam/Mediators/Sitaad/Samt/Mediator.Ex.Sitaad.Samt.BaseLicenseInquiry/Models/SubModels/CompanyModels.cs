

using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    public class Company
    {
        [JsonProperty("title")]
        public string Title { get; set; }
        
        [JsonProperty("national_code")]
        public string NationalCode { get; set; }
        
        [JsonProperty("reg_number")]
        public string RegNumber { get; set; }
    }

    public class CompanyResult
    {
        public string Title { get; set; }

        public string NationalCode { get; set; }

        public string RegNumber { get; set; }

        public static CompanyResult Create(Company company)
        {
            if (company is null)
                return null;

            return new CompanyResult
            {
                Title = company.Title,
                RegNumber = company.RegNumber,
                NationalCode = company.NationalCode,
            };
        }
    }
}
