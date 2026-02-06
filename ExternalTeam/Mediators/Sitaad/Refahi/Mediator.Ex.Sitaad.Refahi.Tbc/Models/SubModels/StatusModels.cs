using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.Tbc.Models.SubModels
{
    /// <summary>
    /// Status part of the response, containing status code and message.
    /// </summary>
    public class Status
    {
        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
