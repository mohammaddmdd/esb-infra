// Models/Status.cs
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.DraftSettlementFinalize.Models.SubModels
{
    public class Data
    {
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }
    }

}
