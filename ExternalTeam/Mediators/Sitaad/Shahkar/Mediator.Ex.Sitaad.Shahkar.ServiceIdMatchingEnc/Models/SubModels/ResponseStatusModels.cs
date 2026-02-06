using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Shahkar.ServiceIdMatchingEnc.Models.SubModels
{
    public class ResponseStatus
    {
        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
