using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models.SubModels
{
    public class CompanyPersonPostResponse
    {
        [JsonProperty("IsTopManager")]
        public long? IsTopManager { get; set; }

        [JsonProperty("SignatureState")]
        public long? SignatureState { get; set; }

        [JsonProperty("TheCIPostType")]
        public PostTypeResponse PostType { get; set; }        
    }

    public class CompanyPersonPostResult
    {
        public long? IsTopManager { get; set; }

        public long? SignatureState { get; set; }

        public PostTypeResult PostType { get; set; }        

        public static CompanyPersonPostResult Set(CompanyPersonPostResponse companyPersonPost)
        {
            if(companyPersonPost is null)
                return null;

            return new CompanyPersonPostResult
            {   
                IsTopManager = companyPersonPost.IsTopManager,
                SignatureState = companyPersonPost.SignatureState,
                PostType = PostTypeResult.Set(companyPersonPost.PostType)
            };
        }
    }
}
