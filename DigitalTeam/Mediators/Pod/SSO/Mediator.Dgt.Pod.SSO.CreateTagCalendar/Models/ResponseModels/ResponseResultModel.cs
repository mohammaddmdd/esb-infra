using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.CreateTagCalendar.Models.ResponseModels
{
    internal class ResponseResult
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("tagName")]
        public string TagName { get; set; }

        [JsonProperty("color")]
        public string Color { get; set; }

        [JsonProperty("creatorUser")]
        public string CreatorUser { get; set; }

        [JsonProperty("tagCode")]
        public string TagCode { get; set; }
    }
}
