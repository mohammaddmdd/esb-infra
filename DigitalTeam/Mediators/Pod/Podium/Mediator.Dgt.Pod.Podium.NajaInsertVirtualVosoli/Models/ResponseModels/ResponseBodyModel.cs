using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.NajaInsertVirtualVosoli.Models.ResponseModels
{
    public class ResponseBody
    {
        [JsonProperty(PropertyName = "addInfoResponse", NullValueHandling = NullValueHandling.Ignore)]
        public ResponseAddInfoResponse AddInfoResponse { get; set; }

        [JsonProperty(NullValueHandling = NullValueHandling.Ignore)]
        public ResponseFault Fault { get; set; }
    }
}

