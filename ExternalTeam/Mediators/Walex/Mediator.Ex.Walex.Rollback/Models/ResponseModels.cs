using JsonWebToken;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Mediator.Ex.Walex.Rollback.Models
{
    public class Response
    {
        [JsonProperty("errorType")]
        public string ErrorType { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("metadata")]
        public JObject Metadata { get; set; }
    }
}
