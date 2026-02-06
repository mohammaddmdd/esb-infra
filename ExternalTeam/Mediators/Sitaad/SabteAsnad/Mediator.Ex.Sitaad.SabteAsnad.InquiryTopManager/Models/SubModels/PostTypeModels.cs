using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models.SubModels
{
    public class PostTypeResponse
    {
        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("Title")]
        public string Title { get; set; }
    }

    public class PostTypeResult
    {
        public string Code { get; set; }

        public string Title { get; set; }

        public static PostTypeResult Set(PostTypeResponse postType)
        {
            if (postType is null)
                return null;

            return new PostTypeResult
            {
                Code = postType.Code,
                Title = postType.Title,
            };
        }
    }
}
