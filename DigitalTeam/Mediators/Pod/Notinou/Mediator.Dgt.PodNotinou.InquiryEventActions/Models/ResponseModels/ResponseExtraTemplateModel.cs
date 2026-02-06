using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models.ResponseModels
{
    public class ResponseExtraTemplate
    {
        [JsonProperty("price")]
        public decimal? Price { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("template")]
        public string Template { get; set; }
    }
}
