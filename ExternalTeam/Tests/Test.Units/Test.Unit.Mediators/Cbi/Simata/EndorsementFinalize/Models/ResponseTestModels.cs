using Newtonsoft.Json;
using Test.Unit.Mediators.Cbi.Simata.EndorsementFinalize.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementFinalize.Models
{
    public class ResponseTest
    {
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [JsonProperty("info")]
        public InfoResponseTest Info { get; set; }
    }
}
