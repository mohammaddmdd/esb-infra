using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models.ResponseModels
{
    public class ResponseResult
    {
        [JsonProperty(PropertyName = "result")]
        public string Result { get; set; }

        [JsonProperty(PropertyName = "statusCode")]
        public int StatusCode { get; set; }
    }
}
