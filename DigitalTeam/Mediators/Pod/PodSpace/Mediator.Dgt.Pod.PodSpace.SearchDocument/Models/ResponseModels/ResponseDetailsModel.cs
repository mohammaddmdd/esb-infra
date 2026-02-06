using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels
{
    public class ResponseDetails
    {
        [JsonProperty("qr_code")]
        public string QrCode { get; set; }
    }
}