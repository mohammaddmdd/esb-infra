using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels
{
    public class ResponseData
    {
        [JsonProperty("count")]
        public int? Count { get; set; }

        [JsonProperty("list")]
        public List<ResponseList> List { get; set; }
    }
}