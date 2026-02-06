using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models.ResponseModels
{
    public class Responsewallet
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
