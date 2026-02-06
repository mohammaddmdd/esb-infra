using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetPoliticalRepresentation.Models.SubModels
{
    public class Status
    {
        [JsonProperty("statusCode")]
        public int? StatusCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
