using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.ManageUnApplyVoucher.Models.ResponseModels
{
    public class ResponseGuildSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }
    }
}
