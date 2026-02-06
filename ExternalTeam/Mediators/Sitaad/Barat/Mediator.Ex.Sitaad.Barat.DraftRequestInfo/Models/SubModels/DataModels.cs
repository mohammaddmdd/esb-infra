using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.DraftRequestInfo.Models.SubModels
{
    public class Data
    {
        [JsonProperty("resCode")]
        public long? ResponseCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResponseMessage { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }
    }
}
