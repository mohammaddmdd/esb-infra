using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Shahkar.ServiceIdMatchingEnc.Models.SubModels;

namespace Mediator.Ex.Sitaad.Shahkar.ServiceIdMatchingEnc.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public ResponseStatus Status { get; set; }
    }
}
