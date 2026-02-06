using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.InquiryActionTemplates.Models.ResponseModels
{
    public class ResponseContent
    {
        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("template")]
        public string Template { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }
    }
}
