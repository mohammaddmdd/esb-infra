using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.PayFacility.Models.ResponseModels
{
    public class ResponseFacility
    {
        [JsonProperty("documentSrv")]
        public ResponseDocument Document { get; set; }
    }
}