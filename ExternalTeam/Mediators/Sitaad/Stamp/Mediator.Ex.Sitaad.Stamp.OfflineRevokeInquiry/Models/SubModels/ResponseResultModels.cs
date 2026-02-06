using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.OfflineRevokeInquiry.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
