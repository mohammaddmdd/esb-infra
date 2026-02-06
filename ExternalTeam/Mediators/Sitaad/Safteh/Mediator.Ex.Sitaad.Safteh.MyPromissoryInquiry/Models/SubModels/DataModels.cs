using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.MyPromissoryInquiry.Models.SubModels
{
    public class Data
    {
        [JsonProperty("resCode")]
        public string ResCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }
    }
}
