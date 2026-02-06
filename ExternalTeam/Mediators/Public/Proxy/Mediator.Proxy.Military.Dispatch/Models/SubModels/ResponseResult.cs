using Newtonsoft.Json;

namespace Mediator.Proxy.Military.Dispatch.Models.SubModels
{

    public class ResponseResult
    {
        [JsonProperty("Result")]
        public ResponseResultData Result { get; set; }
    }
}
