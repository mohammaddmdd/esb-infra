using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.GetPersonImageWithoutNationalCard.Models.SubModels
{
    public class Status
    {
        [JsonProperty("statusCode")]
        public long? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
