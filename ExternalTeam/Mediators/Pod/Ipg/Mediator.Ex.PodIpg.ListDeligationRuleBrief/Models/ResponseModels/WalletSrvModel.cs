using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels
{
    public class WalletSrv
    {
        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}
