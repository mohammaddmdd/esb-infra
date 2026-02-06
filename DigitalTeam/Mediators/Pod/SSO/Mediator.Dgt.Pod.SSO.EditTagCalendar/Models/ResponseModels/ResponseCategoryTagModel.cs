using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.EditTagCalendar.Models.ResponseModels
{
    internal class ResponseCategoryTag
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