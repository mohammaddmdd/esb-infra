using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Models.SubTestModels;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Models
{
    public class ResponseTest
    {
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }
        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }
        [JsonProperty("info")]
        public InfoTest Info { get; set; }
    }
}
