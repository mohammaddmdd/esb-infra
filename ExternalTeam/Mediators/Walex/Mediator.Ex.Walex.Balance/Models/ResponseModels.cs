using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Walex.Balance.Models
{
    public class Response
    {
        [JsonProperty("credit")]
        public decimal? Credit { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }

        [JsonProperty("errorType")]
        public string ErrorType { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("metadata")]
        public JObject Metadata { get; set; }
    }
}
