using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Sana.CheckPersonRegisteration.Models.SubModels
{
    public class ResponseStatus
    {
        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
