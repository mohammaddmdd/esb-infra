using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS97.Models.Submodels
{
    public class Data
    {
        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("data")]
        public InnerData InnerData { get; set; }
    }
}
