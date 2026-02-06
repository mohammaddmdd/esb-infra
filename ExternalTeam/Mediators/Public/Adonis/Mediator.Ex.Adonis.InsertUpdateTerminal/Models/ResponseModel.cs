using Newtonsoft.Json;

namespace Mediator.Ex.Adonis.InsertUpdateTerminal.Models
{
    public class Response
    {
        [JsonProperty("StatusCode")]
        public int? StatusCode { get; set; }

        [JsonProperty("Message")]
        public string Message { get; set; }

        [JsonProperty("Description")]
        public string Description { get; set; }
    }
}
