using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetProviders.Models.ResponseModels
{
    public class ResponseResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }

    }

}
