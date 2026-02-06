using Mediator.Dgt.Pod.PodSpace.ShortLink.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.ShortLink.Models
{
    public class Response
    {
        [JsonProperty("error")]
        public bool? Error { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("developerMessage")]
        public string DeveloperMessage { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
        
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }
    }
}
