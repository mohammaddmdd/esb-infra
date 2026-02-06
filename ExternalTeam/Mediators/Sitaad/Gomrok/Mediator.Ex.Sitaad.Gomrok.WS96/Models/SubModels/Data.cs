using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS96.Models.Submodels
{
    public class Data
    {
        [JsonProperty("errorCode")]
        public int? ErrorCode { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("data")]
        public InnerData InnerData { get; set; }
    }
}
