using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.RoleInquiry.Models.SubModels
{
    public class Info
    {
        [JsonProperty("role")]
        public string Role { get; set; }
    }
}
