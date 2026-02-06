using Mediator.Proxy.BonyadeShahid.GetIsargarInfo.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Proxy.BonyadeShahid.GetIsargarInfo.Models
{
    public class Response
    {
        [JsonProperty("IsSuccess")]
        public bool IsSuccess { get; set; }

        [JsonProperty("RsCode")]
        public int RsCode { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("ResultData")]
        public ResponseResultData ResponseResultData { get; set; }
        
    }
}
