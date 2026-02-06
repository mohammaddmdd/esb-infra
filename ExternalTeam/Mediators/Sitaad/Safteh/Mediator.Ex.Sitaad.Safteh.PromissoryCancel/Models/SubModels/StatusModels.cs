using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryCancel.Models
{
    public class Status
    {
        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
