using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAhval.DeathInquiryDownload.Models.SubModels
{
    public class ServiceStatus
    {
        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public List<string> Status { get; set; }
    }
}
