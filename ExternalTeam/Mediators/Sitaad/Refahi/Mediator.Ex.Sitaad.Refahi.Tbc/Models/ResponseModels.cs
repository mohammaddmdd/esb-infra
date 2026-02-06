using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Refahi.Tbc.Models.SubModels;

namespace Mediator.Ex.Sitaad.Refahi.Tbc.Models
{    
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
