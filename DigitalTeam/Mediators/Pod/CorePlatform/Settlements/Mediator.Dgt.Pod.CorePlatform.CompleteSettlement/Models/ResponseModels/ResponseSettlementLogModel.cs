using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResponseModels
{
    public class ResponseSettlementLog
    {
        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("date")]
        public long? Date { get; set; }
    }
}