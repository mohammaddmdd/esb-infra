using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetActionsOfProfileEvent.Models.ResponseModels
{
    public class ResponseTemplateTest
    {
        [JsonProperty("content")]
        public string Content { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("customizable")]
        public bool? Customizable { get; set; }

        [JsonProperty("customized")]
        public bool? Customized { get; set; }

        [JsonProperty("inherited")]
        public bool? Inherited { get; set; }

        [JsonProperty("templateLevel")]
        public string TemplateLevel { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("price")]
        public long? Price { get; set; }
    }
}
