using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS94.Models.SubModels
{
    public class Data
    {
        [JsonProperty("errorCode")]
        public long? ErrorCode { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("data")]
        public DataResponse DataResponse { get; set; }
    }
}
