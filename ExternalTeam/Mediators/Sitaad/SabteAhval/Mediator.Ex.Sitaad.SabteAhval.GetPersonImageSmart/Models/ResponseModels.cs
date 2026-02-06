
using Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageSmart.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }

    public class XmlResponse
    {
        [JsonProperty("result")]
        public XMLResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}

