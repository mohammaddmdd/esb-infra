using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryEndorsementRequest.Models.SubModels
{
    public class Data
    {
        [JsonProperty("resCode")]
        public string ResponseCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResponseMessage { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }
    }
}
