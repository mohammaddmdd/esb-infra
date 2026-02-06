using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetImageSmart.Models.SubModels
{
    public class Status
    {
        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
