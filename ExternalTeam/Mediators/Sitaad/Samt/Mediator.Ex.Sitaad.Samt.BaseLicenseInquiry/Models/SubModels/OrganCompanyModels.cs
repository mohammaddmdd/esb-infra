using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Samt.BaseLicenseInquiry.Models.SubModels
{
    #region Response
    public class OrganCompany
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("national_code")]
        public string NationalCode { get; set; }

        [JsonProperty("reg_number")]
        public string RegisterNumber { get; set; }
    }
    #endregion

    #region Result
    public class OrganCompanyResult
    {
        public string Title { get; set; }

        public string NationalCode { get; set; }

        public string RegisterNumber { get; set; }

        public static OrganCompanyResult Create(OrganCompany organCompany)
        {
            if (organCompany is null)
                return null;
            return new OrganCompanyResult
            {
                Title = organCompany.Title,
                NationalCode = organCompany.NationalCode,
                RegisterNumber = organCompany.RegisterNumber,
            };
        }
    }
    #endregion
}
