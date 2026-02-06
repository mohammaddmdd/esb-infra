using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }

    public class InnerResponseResult
    {
        [JsonProperty("data")]
        public InnerData InnerData { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}