using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryCancel.Models
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("requestDTO")]
        public object RequestDTO { get; set; }
    }
}
