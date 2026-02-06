using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetPoliticalRepresentation.Models.SubModels
{
    public class ServiceStatus
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public List<string> Status { get; set; }
    }
}
