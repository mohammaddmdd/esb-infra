using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Post.GetAddressByPostCodeV02.Models.SubModels
{
    public class ServiceStatus
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public List<string> Status { get; set; }
    }
}
