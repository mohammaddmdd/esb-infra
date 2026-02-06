using Newtonsoft.Json;

namespace Mediator.Ex.Samat.RelationshipsV3.Models.SubModels
{
    public class ResponseResult
    {        
        [JsonProperty("links")]
        public List<LinkResponse> Links { get; set; }

        [JsonProperty("nodes")]
        public List<NodeResponse> Nodes { get; set; }
    }
}
