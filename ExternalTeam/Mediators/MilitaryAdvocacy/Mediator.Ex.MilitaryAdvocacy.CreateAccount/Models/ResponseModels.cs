using Newtonsoft.Json;

namespace Mediator.Ex.MilitaryAdvocacy.CreateAccount.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("type")]
        public long? Type { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("detail")]
        public string Detail { get; set; }
    }
}
