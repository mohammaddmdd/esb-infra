using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels
{
    public class ResponseResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }
    }
}
