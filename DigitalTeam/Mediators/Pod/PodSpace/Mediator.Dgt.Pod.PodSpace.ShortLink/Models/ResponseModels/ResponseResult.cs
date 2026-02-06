using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.ShortLink.Models.ResponseModels
{
    public class ResponseResult
    {
        [JsonProperty("urlOrContent")]
        public string UrlOrContent { get; set; }

        [JsonProperty("hash")]
        public string Hash { get; set; }

        [JsonProperty("hashText")]
        public string HashText { get; set; }

        [JsonProperty("expireTime")]
        public long? ExpireTime { get; set; }

        [JsonProperty("createTime")]
        public long? CreateTime { get; set; }

        [JsonProperty("userId")]
        public long? UserId { get; set; }

        [JsonProperty("visitCount")]
        public long? VisitCount { get; set; }

        [JsonProperty("isDeleted")]
        public bool? IsDeleted { get; set; }

        [JsonProperty("tags")]
        public string Tags { get; set; }

        [JsonProperty("hashGeneratedMethod")]
        public string HashGeneratedMethod { get; set; }

        [JsonProperty("shortenObjectKind")]
        public string ShortenObjectKind { get; set; }

        [JsonProperty("isURL")]
        public bool? IsUrl { get; set; }
    }
}
