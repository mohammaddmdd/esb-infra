using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
    public class CompanyTypeResponse
    {
        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("State")]
        public int? State { get; set; }

        [JsonProperty("Title")]
        public string Title { get; set; }
    }

    public class CompanyTypeResult
    {
        public string Code { get; set; }

        public int? State { get; set; }

        public string Title { get; set; }

        public static CompanyTypeResult Set(CompanyTypeResponse company)
        {
            if (company is null)
                return null;

            return new CompanyTypeResult
            {
                Code = company.Code,
                State = company.State,
                Title = company.Title,
            };
        }
    }
}
