using Newtonsoft.Json;
using System.ComponentModel;

namespace Mediator.Ex.SabtAsnad.GetLatestInfo.Models.SubModels
{
    public class CICompanyTypeResponse
    {
        [Description("کد")]
        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("State")]
        [Description("وضعیت")]
        public string State { get; set; }

        [JsonProperty("Title")]
        [Description("عنوان واحد")]
        public string Title { get; set; }
    }

    public class CICompanyTypeResult
    {
        [Description("کد")]
        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("State")]
        [Description("وضعیت")]
        public string State { get; set; }

        [JsonProperty("Title")]
        [Description("عنوان واحد")]
        public string Title { get; set; }

        public static CICompanyTypeResult Set(CICompanyTypeResponse response)
        {
            if (response == null) return null;

            return new CICompanyTypeResult
            {
                Code = response.Code,
                State = response.State,
                Title = response.Title
            };
        }
    }
}