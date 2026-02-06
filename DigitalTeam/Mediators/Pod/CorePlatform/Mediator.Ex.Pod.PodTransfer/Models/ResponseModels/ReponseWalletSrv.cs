using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodTransfer.Models.ResponseModels
{
    public class ReponseWalletsrv
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }
    }
}
