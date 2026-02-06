using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.PublishRequestCancel.Models.SubModels
{
    public class Data
    {
        [JsonProperty("resCode")]
        public long? ResCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }
    }
}
