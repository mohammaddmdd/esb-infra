using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.MyDraftInquiry.Models.SubModels
{
    public class Info
    {
        [JsonProperty("list")]
        public List<DraftResponse> List { get; set; }

        [JsonProperty("count")]
        public int? Count { get; set; }
        
    }
}
