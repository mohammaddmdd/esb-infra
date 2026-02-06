using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models.SubModels;

namespace Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public ResponseStatus Status { get; set; }
    }
}
