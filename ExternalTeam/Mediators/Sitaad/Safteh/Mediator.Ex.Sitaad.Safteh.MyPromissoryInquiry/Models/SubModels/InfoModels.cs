using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Models.SubModels
{
    public class Info
    {
        [JsonProperty("list")]
        public List<InfoItem> List { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }
}
