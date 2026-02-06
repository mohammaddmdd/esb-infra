using Newtonsoft.Json;

namespace Mediator.In.Hamyari.DeterminedRequest.Models
{
    public class ErrorResponseModel
    {
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
