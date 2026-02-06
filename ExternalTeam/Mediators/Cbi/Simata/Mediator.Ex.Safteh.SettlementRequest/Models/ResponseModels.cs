using Newtonsoft.Json;
using Mediator.Ex.Safteh.SettlementRequest.Models.SubModels;

namespace Mediator.Ex.Safteh.SettlementRequest.Models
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
