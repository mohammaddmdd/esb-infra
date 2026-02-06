using Newtonsoft.Json;
using Mediator.Ex.Safteh.SettlementFinalize.Models.SubModels;

namespace Mediator.Ex.Safteh.SettlementFinalize.Models
{
    public class Response
    {
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }
    }
}
