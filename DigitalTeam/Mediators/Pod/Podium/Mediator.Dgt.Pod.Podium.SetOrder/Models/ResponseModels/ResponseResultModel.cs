using Newtonsoft.Json;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.ResponseModels
{
    public class ResponseResult
    {
        [JsonProperty("result")]
        public string Result { get; set; }
    }
}
