using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAsnad.GetLatestInfo.Models.SubModels
{
    public class CompanyTypeResponse
    {
        [JsonProperty("CODE")]
        public string Code { get; set; }

        [JsonProperty("STATE")]
        public int? State { get; set; }

        [JsonProperty("TITLE")]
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
