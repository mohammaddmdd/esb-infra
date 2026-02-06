using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.GetBlockInfo.Models.ResponseModels
{
    public class ResponseWallet
    {
        [JsonProperty("code")]            
        public string Code{ get; set; }

        [JsonProperty("name")]
        public string Name{ get; set; }
    }
}
