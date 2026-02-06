using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models.SubModels
{
    public class CompanyTagResponse
    {
        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("TagType")]
        public string TagType { get; set; }

        [JsonProperty("Title")]
        public string Title { get; set; }
    }
    
    public class CompanyTagResult
    {
        public string Code { get; set; }

        public string TagType { get; set; }

        public string Title { get; set; }

        public static CompanyTagResult Set(CompanyTagResponse companyTag)
        {
            if (companyTag is null)
                return null;
            return new CompanyTagResult
            {
                Code = companyTag.Code,
                TagType = companyTag.TagType,
                Title = companyTag.Title,
            };
        }
    }
}
