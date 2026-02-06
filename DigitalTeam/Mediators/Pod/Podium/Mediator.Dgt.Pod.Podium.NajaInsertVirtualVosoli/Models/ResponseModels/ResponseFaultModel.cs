using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models.ResponseModels
{
    public class ResponseFault
    {
        [JsonProperty(PropertyName = "faultcode")]
        public string FaultCode { get; set; }

        [JsonProperty(PropertyName = "faultstring")]
        public string FaultString { get; set; }
    }
}
