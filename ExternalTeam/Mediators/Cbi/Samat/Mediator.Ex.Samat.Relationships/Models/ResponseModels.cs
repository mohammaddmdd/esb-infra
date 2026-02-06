using Newtonsoft.Json;
using Mediator.Ex.Samat.Relationships.Models.SubModels;

namespace Mediator.Ex.Samat.Relationships.Models
{
    public class Response
    {
        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("errorMessage")]
        public string ErrorMessage { get; set; }

        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("causedBy")]
        public string CausedBy { get; set; }

        [JsonProperty("result")]
        public ResponseResult Result { get; set; }
    }
}
