using Mediator.Ex.AutoNovin.Token.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.AutoNovin.Token.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("targetUrl")]
        public string TargetUrl { get; set; }

        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("error")]
        public ResponseError Error { get; set; }

        [JsonProperty("unAuthorizedRequest")]
        public bool? UnAuthorizedRequest { get; set; }

        [JsonProperty("__abp")]
        public bool? Abp { get; set; }
    }
}
