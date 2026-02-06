using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models.ResponseModels
{
    public class ResponseReturn
    {
        [JsonProperty(PropertyName = "errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty(PropertyName = "message")]
        public string Message { get; set; }

        [JsonProperty(PropertyName = "version")]
        public string Version { get; set; }
    }
}
