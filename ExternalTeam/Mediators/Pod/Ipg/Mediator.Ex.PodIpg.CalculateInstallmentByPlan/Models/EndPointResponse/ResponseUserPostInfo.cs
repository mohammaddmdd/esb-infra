using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseUserPostInfo
    {
        [JsonProperty("postId")]
        public long?  PostId { get; set; }
        [JsonProperty("liked")]
        public bool? Liked { get; set; }
        [JsonProperty("disliked")]
        public bool? Disliked { get; set; }
        [JsonProperty("favorite")]
        public bool? Favorite { get; set; }
    }
}
