using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models.ResponseModels
{
    public class ResponseAddInfoResponse
    {
        [JsonProperty(PropertyName = "return")]
        public ResponseReturn Return { get; set; }
    }
}
