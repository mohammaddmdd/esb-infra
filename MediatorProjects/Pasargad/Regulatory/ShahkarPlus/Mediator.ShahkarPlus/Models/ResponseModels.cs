using Mediator.ShahkarPlus.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.ShahkarPlus.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public ResponseStatus Status { get; set; }
    }
}
