using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels
{
    public class ResponseFinancialLevel
    {
        [JsonProperty("level")]
        public string Level { get; set; }

        [JsonProperty("levelName")]
        public string LevelName { get; set; }

        [JsonProperty("value")]
        public long? Value { get; set; }
    }
}