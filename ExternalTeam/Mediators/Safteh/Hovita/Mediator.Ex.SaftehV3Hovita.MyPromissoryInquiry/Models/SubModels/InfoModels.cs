using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.SaftehV3Hovita.MyPromissoryInquiry.Models.SubModels
{
    public class Info
    {
        [JsonProperty("list")]
        public List<PromissoryListResponse> List { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }
}
